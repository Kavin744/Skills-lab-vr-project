using System.Collections;
using UnityEngine;
using VRTK;

/// <summary>
/// Attach to the syringe's SnapDropZone GameObject.
///
/// Handles two attach flows:
///   1. Bare needle (layer: needle) held in hand — proximity check every frame.
///      When needle tip is within AttachDistance of the syringe tip, the needle
///      snaps onto the syringe, grab is disabled, and the assembled syringe
///      remains held in the left hand.
///   2. Capped needle (tag: needleCap) — legacy cap-removal flow unchanged.
///
/// Attach this component alongside VRTK_SnapDropZone on the syringe SnapDropZone.
/// </summary>
[RequireComponent(typeof(VRTK_SnapDropZone))]
[RequireComponent(typeof(AudioSource))]
public class NeedleAttacher : MonoBehaviour
{
    const string NEEDLE_LAYER = "needle";
    const string NEEDLE_CAP_TAG = "needleCap";
    const string VRTK_SCRIPTS_TAG = "vrtk_scripts";
    const string LEFT_CONTROLLER_NAME = "LeftController";

    [Tooltip("World-space distance (metres) at which the needle snaps onto the syringe tip.")]
    public float attachDistance = 0.03f;

    [Tooltip("AudioClip played when the needle attaches. Assign in Inspector.")]
    public AudioClip snapSound;

    private VRTK_SnapDropZone snapDropZone;
    private AudioSource audioSource;
    private Transform syringeTip;

    // Syringe root — needed to re-grab as one object in the left hand
    private VRTK_InteractableObject syringeInteract;
    private Transform leftController;

    // Needle being tracked for proximity each frame (held-in-hand flow)
    private VRTK_InteractableObject trackedNeedleInteract;
    private bool attachmentInProgress;

    void Start()
    {
        snapDropZone = GetComponent<VRTK_SnapDropZone>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        syringeTip = transform; // SnapDropZone IS the tip

        // Walk up to find the syringe root with PullSyringe
        Transform t = transform.parent;
        while (t != null)
        {
            if (t.GetComponent<PullSyringe>() != null)
            {
                syringeInteract = t.GetComponent<VRTK_InteractableObject>();
                break;
            }
            t = t.parent;
        }

        // Cache left controller for re-grabbing assembled syringe
        GameObject vrtkScripts = GameObject.FindWithTag(VRTK_SCRIPTS_TAG);
        if (vrtkScripts != null)
        {
            Transform lc = vrtkScripts.transform.Find(LEFT_CONTROLLER_NAME);
            if (lc != null) leftController = lc;
        }
    }

    void Update()
    {
        // Already snapped or attachment already running — skip
        if (attachmentInProgress) return;
        if (snapDropZone.GetCurrentSnappedObject() != null) return;

        // If we have a tracked needle, check proximity
        if (trackedNeedleInteract != null)
        {
            if (!trackedNeedleInteract.IsGrabbed())
            {
                trackedNeedleInteract = null;
                return;
            }

            float dist = Vector3.Distance(trackedNeedleInteract.transform.position, syringeTip.position);
            if (dist <= attachDistance)
            {
                StartCoroutine(AttachHeldNeedle(trackedNeedleInteract.gameObject));
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (snapDropZone.GetCurrentSnappedObject() != null) return;
        if (attachmentInProgress) return;

        // --- Flow 1: bare needle held in hand ---
        if (LayerMask.LayerToName(other.gameObject.layer) == NEEDLE_LAYER)
        {
            VRTK_InteractableObject interact = other.GetComponent<VRTK_InteractableObject>()
                                               ?? other.GetComponentInParent<VRTK_InteractableObject>();
            if (interact != null && interact.IsGrabbed())
            {
                trackedNeedleInteract = interact;
            }
            return;
        }

        // --- Flow 2: capped needle (cap enters trigger) ---
        if (other.gameObject.CompareTag(NEEDLE_CAP_TAG))
        {
            Transform needleRoot = other.transform.parent;
            if (needleRoot == null) return;

            Transform needleChild = FindNeedleChild(needleRoot);
            if (needleChild == null)
            {
                Debug.LogWarning("[NeedleAttacher] Could not find needle-layer child inside cap parent.");
                return;
            }
            StartCoroutine(AttachCappedNeedle(other.gameObject, needleChild.gameObject));
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Stop tracking if the needle leaves the trigger before snapping
        if (trackedNeedleInteract != null && other.gameObject == trackedNeedleInteract.gameObject)
        {
            trackedNeedleInteract = null;
        }
    }

    // -------------------------------------------------------------------------
    // Flow 1: bare needle already held in hand
    // -------------------------------------------------------------------------

    /// <summary>
    /// Releases the needle from the controller, parents it to the snap zone,
    /// plays the snap sound, and re-grabs the assembled syringe with the left hand.
    /// </summary>
    private IEnumerator AttachHeldNeedle(GameObject needle)
    {
        attachmentInProgress = true;
        trackedNeedleInteract = null;

        VRTK_InteractableObject needleInteract = needle.GetComponent<VRTK_InteractableObject>();

        // 1. Release the needle from whichever controller is holding it
        if (needleInteract != null && needleInteract.IsGrabbed())
        {
            needleInteract.ForceStopInteracting();
        }

        // Wait one frame for VRTK to finish the release
        yield return null;

        // 2. Disable needle physics and grab so it can't be picked up again
        Rigidbody needleRb = needle.GetComponent<Rigidbody>();
        if (needleRb != null)
        {
            needleRb.isKinematic = true;
            needleRb.useGravity = false;
        }

        if (needleInteract != null)
        {
            needleInteract.isGrabbable = false;
        }

        // 3. Snap: parent needle to snap zone and align its position
        needle.transform.SetParent(snapDropZone.transform, false);
        needle.transform.localPosition = Vector3.zero;
        needle.transform.localRotation = Quaternion.identity;

        // 4. Inform VRTK snap zone so HasNeedle() returns true
        snapDropZone.ForceSnap(needle);

        // 5. Play snap sound
        PlaySnapSound();

        // 6. Re-grab the assembled syringe with the left hand
        yield return null;
        GrabAssembledSyringeWithLeftHand();

        Debug.Log($"[NeedleAttacher] '{needle.name}' attached to syringe via proximity.");
        attachmentInProgress = false;
    }

    // -------------------------------------------------------------------------
    // Flow 2: capped needle (legacy)
    // -------------------------------------------------------------------------

    /// <summary>
    /// Detaches the cap, exposes the bare needle, and snaps it into the syringe.
    /// </summary>
    private IEnumerator AttachCappedNeedle(GameObject cap, GameObject needle)
    {
        attachmentInProgress = true;

        VRTK_InteractableObject capInteract = cap.GetComponent<VRTK_InteractableObject>();
        if (capInteract != null && capInteract.IsGrabbed())
            capInteract.ForceStopInteracting();

        VRTK_InteractableObject needleInteract = needle.GetComponent<VRTK_InteractableObject>();
        if (needleInteract != null && needleInteract.IsGrabbed())
            needleInteract.ForceStopInteracting();

        yield return null;

        cap.SetActive(false);

        needle.transform.SetParent(null, true);

        Rigidbody needleRb = needle.GetComponent<Rigidbody>();
        if (needleRb != null)
        {
            needleRb.useGravity = false;
            needleRb.isKinematic = true;
        }

        if (needleInteract != null)
            needleInteract.isGrabbable = false;

        needle.transform.position = snapDropZone.transform.position;
        snapDropZone.ForceSnap(needle);

        PlaySnapSound();

        yield return null;
        GrabAssembledSyringeWithLeftHand();

        Debug.Log($"[NeedleAttacher] '{needle.name}' (capped) attached to syringe.");
        attachmentInProgress = false;
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    /// <summary>Plays the snap sound if a clip is assigned.</summary>
    private void PlaySnapSound()
    {
        if (snapSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(snapSound);
        }
    }

    /// <summary>
    /// Forces the left controller to grab the assembled syringe so the full
    /// object is held as one unit in the left hand.
    /// </summary>
    private void GrabAssembledSyringeWithLeftHand()
    {
        if (leftController == null || syringeInteract == null) return;

        // Only re-grab if the syringe is not already held by the left hand
        VRTK_InteractGrab leftGrab = leftController.GetComponent<VRTK_InteractGrab>();
        if (leftGrab == null) return;

        if (leftGrab.GetGrabbedObject() == syringeInteract.gameObject) return;

        VRTK_InteractTouch leftTouch = leftController.GetComponent<VRTK_InteractTouch>();
        if (leftTouch == null) return;

        leftTouch.ForceTouch(syringeInteract.gameObject);
        leftGrab.AttemptGrab();
    }

    /// <summary>Recursively finds the first child on the needle layer.</summary>
    private Transform FindNeedleChild(Transform root)
    {
        foreach (Transform child in root)
        {
            if (LayerMask.LayerToName(child.gameObject.layer) == NEEDLE_LAYER)
                return child;

            Transform found = FindNeedleChild(child);
            if (found != null) return found;
        }
        return null;
    }
}
