using UnityEngine;
using VRTK;

/// <summary>
/// Attach to a syringe root GameObject.
/// When a grabbed needle (or capped needle) comes within snapDistance of
/// syringeTip, the needle is snapped onto the syringe, parented under
/// syringeTip, its grab is disabled, and a click sound plays.
/// The assembled syringe is then held as one object by whichever hand holds it.
/// </summary>
[RequireComponent(typeof(VRTK_InteractableObject))]
public class SyringeAssembler : MonoBehaviour
{
    [Header("Attachment")]
    /// <summary>Transform at the syringe tip (assign the SnapDropZone transform).</summary>
    public Transform syringeTip;

    /// <summary>Proximity threshold in metres that triggers attachment (0.03 = 3 cm).</summary>
    public float snapDistance = 0.03f;

    [Header("Audio")]
    /// <summary>Short click/snap sound played on attachment. Assign in Inspector.</summary>
    public AudioClip snapSound;

    private VRTK_InteractableObject syringeInteract;
    private AudioSource audioSource;
    private bool hasNeedle = false;

    const string NEEDLE_LAYER = "needle";
    const string NEEDLE_CAP_TAG = "needleCap";

    void Start()
    {
        syringeInteract = GetComponent<VRTK_InteractableObject>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.volume = 1f;
    }

    void Update()
    {
        if (hasNeedle) return;
        if (syringeTip == null) return;
        if (!syringeInteract.IsGrabbed()) return;

        // Broad-phase: find all colliders within snapDistance of the syringe tip.
        // Includes both trigger and non-trigger colliders.
        Collider[] nearby = Physics.OverlapSphere(
            syringeTip.position,
            snapDistance,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide);

        foreach (Collider col in nearby)
        {
            // Skip colliders that belong to this syringe
            if (col.transform.IsChildOf(transform)) continue;

            // Find the VRTK_InteractableObject on or above this collider
            VRTK_InteractableObject grabbed = col.GetComponentInParent<VRTK_InteractableObject>();
            if (grabbed == null || !grabbed.IsGrabbed()) continue;

            // grabbed is the VRTK_InteractableObject's GameObject — search its subtree,
            // then one sibling level up (same assembly root), not transform.root.
            Transform needleTransform = FindNeedleInSubtree(grabbed.transform);
            if (needleTransform == null)
            {
                Transform parent = grabbed.transform.parent;
                if (parent != null && !IsHandOrPlayer(parent))
                    needleTransform = FindNeedleInSubtree(parent);
            }
            if (needleTransform == null) continue;

            Attach(grabbed, needleTransform.gameObject);
            return;
        }
    }

    /// <summary>
    /// Called by PlayerInteraction when the player presses G while holding
    /// a syringe in one hand and a needle/cap in the other.
    /// Returns true if assembly succeeded.
    /// </summary>
    public bool TriggerAssembly(GameObject needleOrCap)
    {
        if (hasNeedle) return false;

        // Search the held object's own subtree first.
        // Do NOT use transform.root — in desktop mode the object is parented
        // to the hand grab point (under the camera), so root = the player GameObject.
        Transform needle = FindNeedleInSubtree(needleOrCap.transform);

        // If not found the user may have picked up just the cap (needleCover);
        // the actual needle is a sibling one level up in the assembly root.
        // Walk up one level but stop at any hand/player object.
        if (needle == null)
        {
            Transform parent = needleOrCap.transform.parent;
            if (parent != null && !IsHandOrPlayer(parent))
                needle = FindNeedleInSubtree(parent);
        }

        if (needle == null)
        {
            Debug.LogWarning($"[SyringeAssembler] No needle-layer object found in '{needleOrCap.name}'.");
            return false;
        }

        PerformAttach(needleOrCap, needle.gameObject);
        return true;
    }

    /// <summary>
    /// VR proximity path: finds a grabbed needle near the syringe tip and attaches it.
    /// </summary>
    private void Attach(VRTK_InteractableObject grabbedInteract, GameObject needle)
    {
        // Release VRTK grab before performing the shared attachment
        grabbedInteract.ForceStopInteracting();
        grabbedInteract.isGrabbable = false;

        PerformAttach(grabbedInteract.gameObject, needle);
    }

    /// <summary>
    /// Shared attachment logic used by both VR proximity and desktop G-key paths.
    /// Hides the cap, freezes physics, parents needle to syringeTip, plays sound.
    /// </summary>
    private void PerformAttach(GameObject grabbed, GameObject needle)
    {
        hasNeedle = true;

        // 1. Hide the cap — either the grabbed object itself or a sibling tagged needleCap
        if (grabbed.CompareTag(NEEDLE_CAP_TAG))
        {
            grabbed.SetActive(false);
        }
        else
        {
            Transform root = needle.transform.parent;
            if (root != null)
            {
                foreach (Transform sibling in root)
                {
                    if (sibling.CompareTag(NEEDLE_CAP_TAG))
                    {
                        sibling.gameObject.SetActive(false);
                        break;
                    }
                }
            }
        }

        // 2. Disable VRTK grab on the needle itself (if present)
        VRTK_InteractableObject needleInteract = needle.GetComponent<VRTK_InteractableObject>();
        if (needleInteract != null)
        {
            needleInteract.ForceStopInteracting();
            needleInteract.isGrabbable = false;
        }

        // 3. Freeze needle physics
        Rigidbody needleRb = needle.GetComponent<Rigidbody>();
        if (needleRb != null)
        {
            needleRb.isKinematic = true;
            needleRb.useGravity = false;
        }

        // 4. Parent needle under syringeTip so PullSyringe.HasNeedle() finds it
        needle.transform.SetParent(syringeTip, false);
        needle.transform.localPosition = Vector3.zero;
        needle.transform.localRotation = Quaternion.identity;

        // 5. Play snap sound
        if (snapSound != null)
            audioSource.PlayOneShot(snapSound);

        Debug.Log($"[SyringeAssembler] '{needle.name}' snapped onto '{gameObject.name}'.");
    }

    /// <summary>
    /// Searches start and all its descendants for a needle-layer Transform.
    /// Does NOT walk up to transform.root — call this with a known assembly node.
    /// </summary>
    private Transform FindNeedleInSubtree(Transform start)
    {
        if (LayerMask.LayerToName(start.gameObject.layer) == NEEDLE_LAYER)
            return start;

        foreach (Transform child in start.GetComponentsInChildren<Transform>(true))
        {
            if (LayerMask.LayerToName(child.gameObject.layer) == NEEDLE_LAYER)
                return child;
        }
        return null;
    }

    /// <summary>
    /// Returns true when t is a hand grab point or player-level object,
    /// i.e. we should not search further up the hierarchy.
    /// </summary>
    private bool IsHandOrPlayer(Transform t)
    {
        return t.GetComponent<Camera>()              != null
            || t.GetComponent<PlayerInteraction>()   != null
            || t.GetComponent<CharacterController>() != null;
    }

    void OnDrawGizmosSelected()
    {
        if (syringeTip == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(syringeTip.position, snapDistance);
    }
}
