using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionDistance = 4f;
    public LayerMask interactableLayer;

    [Header("Right Hand")]
    public Transform handPosition;

    [Header("Left Hand")]
    public Transform leftHandPosition;

    [Header("UI")]
    public TextMeshPro interactionText;
    public Image crosshair;

    [Header("Hand Controllers")]
    public Transform rightHandController;
    public HandController handController;

    // Right-hand state
    private GameObject heldObject;
    private Rigidbody heldObjectRb;

    // Left-hand state
    private GameObject leftHeldObject;
    private Rigidbody leftHeldObjectRb;

    private Camera playerCamera;
    private GameObject lastLookedObject;

    private const float HandApproachDistance = 0.15f;
    private const float HandApproachSpeed    = 2f;
    private Vector3    rightHandOriginalLocalPos;
    private Vector3    leftHandOriginalLocalPos;
    private Quaternion rightHandOriginalLocalRot;
    private bool handsApproaching   = false;
    private bool handsReachedTarget = false;

    // Vial docking state — tracks when the vial is snapped onto the needle tip
    private bool       vialDocked             = false;
    private Transform  vialOriginalParent     = null;
    private Vector3    vialOriginalLocalPos   = Vector3.zero;
    private Quaternion vialOriginalLocalRot   = Quaternion.identity;
    private Transform  needleTip             = null;

    void Start()
    {
        playerCamera = Camera.main;

        // Resolve right-hand grab point
        if (handPosition == null)
        {
            GameObject grabPoint = GameObject.Find("GrabPoint");
            if (grabPoint != null)
                handPosition = grabPoint.transform;
            else
            {
                GameObject hand = new GameObject("HandPosition");
                hand.transform.SetParent(playerCamera.transform);
                hand.transform.localPosition = new Vector3(0.3f, -0.2f, 0.5f);
                handPosition = hand.transform;
            }
        }

        // Resolve left-hand grab point
        if (leftHandPosition == null)
        {
            GameObject leftGrabPoint = GameObject.Find("LeftGrabPoint");
            if (leftGrabPoint != null)
                leftHandPosition = leftGrabPoint.transform;
            else
            {
                GameObject hand = new GameObject("LeftHandPosition");
                hand.transform.SetParent(playerCamera.transform);
                hand.transform.localPosition = new Vector3(-0.3f, -0.2f, 0.5f);
                leftHandPosition = hand.transform;
            }
        }

        if (handController == null)
            handController = GetComponentInChildren<HandController>();
    }

    void Update()
    {
        CheckForInteractable();
        HandleInteraction();
        HandleObjectUse();
    }

    void CheckForInteractable()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            Rigidbody rb = hit.collider.GetComponentInParent<Rigidbody>();
            GameObject hitObject = rb != null ? rb.gameObject : hit.collider.gameObject;

            if (CanInteractWith(hitObject))
            {
                lastLookedObject = hitObject;
                UpdateUI(hitObject);
                if (crosshair != null) crosshair.color = Color.green;
            }
            else
            {
                lastLookedObject = null;
                ResetUI();
            }
        }
        else
        {
            lastLookedObject = null;
            ResetUI();
        }
    }

    void HandleInteraction()
    {
        // Right hand — E key
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject != null)            DropObject(Hand.Right);
            else if (lastLookedObject != null) PickUpObject(lastLookedObject, Hand.Right);
        }

        // Left hand — Q key (identical behaviour to right hand)
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (leftHeldObject != null)        DropObject(Hand.Left);
            else if (lastLookedObject != null) PickUpObject(lastLookedObject, Hand.Left);
        }
    }

    void HandleObjectUse()
    {
        // Right hand — left click
        if (Input.GetMouseButtonDown(0) && heldObject != null)
            UseHeldObject(heldObject);

        // Left hand — right click
        if (Input.GetMouseButtonDown(1) && leftHeldObject != null)
            UseHeldObject(leftHeldObject);

        // F released — undock needle from vial, return ONLY the syringe (right hand) to original position
        if (Input.GetKey(KeyCode.F))
        {
            HandleHandTransfer();
        }
        else if (handsApproaching)
        {
            // Undock vial first if still docked
            if (vialDocked && leftHeldObject != null)
                UndockVial();

            // Return right hand (syringe) position AND rotation back to original
            handPosition.localPosition = Vector3.Lerp(
                handPosition.localPosition,
                rightHandOriginalLocalPos,
                HandApproachSpeed * Time.deltaTime);

            handPosition.localRotation = Quaternion.Slerp(
                handPosition.localRotation,
                rightHandOriginalLocalRot,
                HandApproachSpeed * Time.deltaTime);

            if (Vector3.Distance(handPosition.localPosition, rightHandOriginalLocalPos) < 0.001f)
            {
                handPosition.localPosition = rightHandOriginalLocalPos;
                handPosition.localRotation = rightHandOriginalLocalRot;
                handsApproaching   = false;
                handsReachedTarget = false;
            }
        }
			  
        // Needle-to-syringe assembly — G
        if (Input.GetKeyDown(KeyCode.G))
            HandleAssembly();
    }

    /// <summary>Picks up an object and parents it to the given hand's grab point.</summary>
    void PickUpObject(GameObject obj, Hand hand)
    {
        Rigidbody rb = obj.GetComponentInParent<Rigidbody>();
        if (rb == null) return;

        GameObject rootObj = rb.gameObject;

        // Prevent grabbing an object already held by either hand
        if (rootObj == heldObject || rootObj == leftHeldObject) return;

        Transform grabPoint = hand == Hand.Right ? handPosition : leftHandPosition;

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rootObj.transform.SetParent(grabPoint);
        rootObj.transform.localPosition = Vector3.zero;
        rootObj.transform.localRotation = Quaternion.identity;

        foreach (Collider col in rootObj.GetComponentsInChildren<Collider>())
            col.enabled = false;

        if (hand == Hand.Right)
        {
            heldObject = rootObj;
            heldObjectRb = rb;
        }
        else
        {
            leftHeldObject = rootObj;
            leftHeldObjectRb = rb;
        }

        if (handController != null)
            handController.AnimateGrab(true, hand);

        Debug.Log($"[{hand} Hand] Picked up: {rootObj.name}");
    }

    /// <summary>Drops the object held by the given hand.</summary>
    void DropObject(Hand hand)
    {
        GameObject obj = hand == Hand.Right ? heldObject : leftHeldObject;
        Rigidbody rb   = hand == Hand.Right ? heldObjectRb : leftHeldObjectRb;

        if (obj == null) return;

        obj.transform.SetParent(null);

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        foreach (Collider col in obj.GetComponentsInChildren<Collider>())
            col.enabled = true;

        if (handController != null)
            handController.AnimateGrab(false, hand);

        Debug.Log($"[{hand} Hand] Dropped: {obj.name}");

        if (hand == Hand.Right)
        {
            heldObject = null;
            heldObjectRb = null;
        }
        else
        {
            leftHeldObject = null;
            leftHeldObjectRb = null;
        }
    }

    /// <summary>Fires a use interaction from the held object toward the centre of the screen.</summary>
    void UseHeldObject(GameObject obj)
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));
        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance)) return;

        InjectionZone injectionZone = hit.collider.GetComponent<InjectionZone>();
        if (injectionZone != null && (obj.name.Contains("Syringe") || obj.name.Contains("syringe")))
        {
            Debug.Log("Injecting patient at " + hit.collider.gameObject.name);
            PullSyringe syringe = obj.GetComponent<PullSyringe>();
            if (syringe != null)
                Debug.Log("Used syringe with medicine");
        }

        PatientPerson patient = hit.collider.GetComponentInParent<PatientPerson>();
        if (patient != null)
            Debug.Log("Interacting with patient: " + patient.patient.mName);
    }

    /// <summary>
    /// Assembles a needle onto a syringe when G is pressed.
    /// One hand must hold a syringe (with SyringeAssembler), the other a needle/cap.
    /// On success the needle hand is cleared — the assembled syringe is held as one piece.
    /// </summary>
    void HandleAssembly()
    {
        SyringeAssembler rightAssembler = heldObject     != null ? heldObject.GetComponent<SyringeAssembler>()     : null;
        SyringeAssembler leftAssembler  = leftHeldObject != null ? leftHeldObject.GetComponent<SyringeAssembler>() : null;

        // Right hand = syringe, left hand = needle
        if (rightAssembler != null && leftHeldObject != null)
        {
            if (rightAssembler.TriggerAssembly(leftHeldObject))
            {
                // Needle is now parented to syringe tip — clear the left-hand reference
                if (handController != null) handController.AnimateGrab(false, Hand.Left);
                leftHeldObject    = null;
                leftHeldObjectRb  = null;
                Debug.Log("[PlayerInteraction] Needle assembled onto right-hand syringe.");
            }
            return;
        }

        // Left hand = syringe, right hand = needle
        if (leftAssembler != null && heldObject != null)
        {
            if (leftAssembler.TriggerAssembly(heldObject))
            {
                if (handController != null) handController.AnimateGrab(false, Hand.Right);
                heldObject    = null;
                heldObjectRb  = null;
                Debug.Log("[PlayerInteraction] Needle assembled onto left-hand syringe.");
            }
            return;
        }

        Debug.LogWarning("[PlayerInteraction] G pressed — no valid syringe + needle combination in hands.");
    }

    /// <summary>
    /// While F is held:
    ///   Right hand = syringe, Left hand = medicine vial (held upright or inverted).
    ///   Step 1 — syringe moves BELOW the vial and rotates to point straight UP.
    ///   Step 2 — needle tip rises and touches the BOTTOM of the vial (needle pierces in from below).
    ///   Step 3 — syringe fills smoothly while docked.
    ///   On F release — syringe returns to its original local position and rotation.
    /// Also handles syringe-to-syringe transfer.
    /// </summary>
    void HandleHandTransfer()
    {
        DesktopSyringeController rightSyringe = heldObject     != null ? heldObject.GetComponentInChildren<DesktopSyringeController>()     : null;
        DesktopSyringeController leftSyringe  = leftHeldObject != null ? leftHeldObject.GetComponentInChildren<DesktopSyringeController>() : null;
        MedicineData             leftMedicine  = leftHeldObject != null ? leftHeldObject.GetComponentInChildren<MedicineData>()             : null;
        MedicineData             rightMedicine = heldObject     != null ? heldObject.GetComponentInChildren<MedicineData>()                 : null;

        bool validTransfer = (rightSyringe != null && leftMedicine  != null)
                          || (leftSyringe  != null && rightMedicine != null)
                          || (rightSyringe != null && leftSyringe   != null);

        if (!validTransfer) return;

        // ── Step 1: Capture original RIGHT hand position + rotation on first frame F is held ──
        if (!handsApproaching)
        {
            rightHandOriginalLocalPos = handPosition.localPosition;
            rightHandOriginalLocalRot = handPosition.localRotation;
            handsApproaching   = true;
            handsReachedTarget = false;
        }

        // ── Move syringe directly in WORLD SPACE ────────────────────────────────────────────────────────────
        // Move heldObject (syringe) directly — no grab-point / camera-local math.
        // Target: syringe sits ABOVE the vial, needle pointing straight DOWN.
        //
        //   [syringe]  needle facing down
        //       ↓
        //    [vial]   leftHeldObject  (stays still in left hand)
        //
        // SyringeReach = gap between vial centre and syringe root.
        // Increase if the needle tip doesn't reach the vial; decrease if it overshoots.
        // ─────────────────────────────────────────────────────────────────────────────────

        const float SyringeReach = 0.15f;

        // Target world position: directly above the vial
        Vector3 vialWorldPos      = leftHeldObject.transform.position;
        Vector3 syringeTargetPos  = vialWorldPos + Vector3.up * SyringeReach;

        // Target world rotation: syringe vertical, needle pointing straight DOWN
        // Euler(90, 0, 0) tilts the object from its default forward-facing pose to point downward
        Quaternion needleDownRot = Quaternion.Euler(-0f, 0f, 0f);

        if (!handsReachedTarget)
        {
            // Move syringe object directly in world space
            heldObject.transform.position = Vector3.Lerp(
                heldObject.transform.position,
                syringeTargetPos,
                HandApproachSpeed * Time.deltaTime);

            // Rotate syringe so its forward/needle faces straight down
            heldObject.transform.rotation = Quaternion.Slerp(
                heldObject.transform.rotation,
                needleDownRot,
                HandApproachSpeed * Time.deltaTime);

            if (Vector3.Distance(heldObject.transform.position, syringeTargetPos) < 0.015f)
            {
                heldObject.transform.position = syringeTargetPos;
                heldObject.transform.rotation = needleDownRot;
                handsReachedTarget = true;
            }

            return; // Don't fill or dock until needle reaches vial
        }

        // ── Step 2: Dock needle into vial bottom (once, when they first meet) ──
        if (!vialDocked && rightSyringe != null && leftMedicine != null && leftHeldObject != null)
            DockVialOntoNeedle(leftHeldObject, heldObject);

        // ── Step 3: Fill syringe while docked ──
        if (rightSyringe != null && leftMedicine  != null) { rightSyringe.FillFromSource(leftMedicine);          return; }
        if (leftSyringe  != null && rightMedicine != null) { leftSyringe.FillFromSource(rightMedicine);          return; }
        if (rightSyringe != null && leftSyringe   != null) { rightSyringe.ReceiveFromSyringe(leftSyringe); }
    }

    /// <summary>
    /// Inserts the syringe needle into the top of the vial.
    /// VIAL stays completely still — only the syringe moved to reach it.
    /// Syringe is re-parented to the vial so they stay connected while filling.
    /// </summary>
    void DockVialOntoNeedle(GameObject vial, GameObject syringe)
    {
        needleTip = FindNeedleTip(syringe.transform);
        if (needleTip == null)
        {
            Debug.LogWarning("[PlayerInteraction] Could not find needle tip — docking skipped.");
            return;
        }

        // Save syringe's original parent so we can restore on undock
        vialOriginalParent   = syringe.transform.parent;
        vialOriginalLocalPos = syringe.transform.localPosition;
        vialOriginalLocalRot = syringe.transform.localRotation;

        // Parent syringe to vial — vial never moves, syringe stays inserted
        syringe.transform.SetParent(vial.transform);

        vialDocked = true;
        Debug.Log("[PlayerInteraction] Needle inserted into vial — filling started.");
    }

    /// <summary>
    /// Pulls the syringe out of the vial and returns it to the right hand grab point.
    /// Vial stays in left hand untouched.
    /// </summary>
    void UndockVial()
    {
        if (heldObject == null || !vialDocked) return;

        // Re-parent syringe back to right hand grab point
        heldObject.transform.SetParent(handPosition);
        heldObject.transform.localPosition = Vector3.zero;
        heldObject.transform.localRotation = Quaternion.identity;

        vialDocked = false;
        needleTip  = null;
        Debug.Log("[PlayerInteraction] Needle pulled out — syringe back in right hand.");
    }

    /// <summary>
    /// Finds the needle tip transform on the syringe.
    /// Checks for child named "Pointer", "NeedleTip", "needle", or a VRTK_SnapDropZone.
    /// </summary>
    Transform FindNeedleTip(Transform syringeRoot)
    {
        // Common names used in your prefabs
        string[] tipNames = { "Pointer", "NeedleTip", "needle", "Tip", "SnapDropZone" };
        foreach (string name in tipNames)
        {
            Transform found = FindChildByName(syringeRoot, name);
            if (found != null) return found;
        }
        // Fallback: any child on the "needle" layer
        foreach (Transform child in syringeRoot.GetComponentsInChildren<Transform>())
        {
            if (LayerMask.LayerToName(child.gameObject.layer) == "needle")
                return child;
        }
        return null;
    }

    Transform FindChildByName(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName) return child;
            Transform found = FindChildByName(child, childName);
            if (found != null) return found;
        }
        return null;
    }

    bool CanInteractWith(GameObject obj)
    {
        if (obj == null) return false;

        // Skip objects already held by either hand
        Rigidbody rb = obj.GetComponentInParent<Rigidbody>();
        if (rb != null)
        {
            GameObject root = rb.gameObject;
            if (root == heldObject || root == leftHeldObject) return false;
        }

        // Tagged interactables
        Transform t = obj.transform;
        while (t != null)
        {
            if (t.CompareTag("waterCup") || t.CompareTag("medicineCup")) return true;
            t = t.parent;
        }

        // Script-tagged interactables
        if (obj.GetComponentInParent<Item>()                      != null) return true;
        if (obj.GetComponentInParent<MedicineData>()              != null) return true;
        if (obj.GetComponentInParent<DesktopSyringeController>()  != null) return true;

        // Any Rigidbody — kinematic or not — is pickable
        if (rb != null) return true;

        return false;
    }

    void UpdateUI(GameObject obj)
    {
        if (interactionText == null) return;

        string rightLine = heldObject != null
            ? $"[E] Drop {heldObject.name}  [LMB] Use"
            : $"[E] Pick up {obj.name}";

        string leftLine = leftHeldObject != null
            ? $"[Q] Drop {leftHeldObject.name}  [RMB] Use"
            : $"[Q] Pick up {obj.name}";

        interactionText.text = rightLine + "\n" + leftLine;
    }

    void ResetUI()
    {
        if (crosshair != null) crosshair.color = Color.white;
        if (interactionText == null) return;

        bool rightBusy = heldObject != null;
        bool leftBusy  = leftHeldObject != null;

        if (!rightBusy && !leftBusy) { interactionText.text = ""; return; }

        string rightLine = rightBusy ? $"Holding (R): {heldObject.name}  [E] Drop  [LMB] Use" : "";
        string leftLine  = leftBusy  ? $"Holding (L): {leftHeldObject.name}  [Q] Drop  [RMB] Use" : "";

        // Transfer hint
        DesktopSyringeController rightSyringe = rightBusy ? heldObject.GetComponent<DesktopSyringeController>()     : null;
        DesktopSyringeController leftSyringe  = leftBusy  ? leftHeldObject.GetComponent<DesktopSyringeController>() : null;
        MedicineData             leftMedicine  = leftBusy  ? leftHeldObject.GetComponent<MedicineData>()             : null;
        MedicineData             rightMedicine = rightBusy ? heldObject.GetComponent<MedicineData>()                 : null;

        bool syringeToMedicine = (rightSyringe != null && leftMedicine  != null)
                               || (leftSyringe  != null && rightMedicine != null);
        bool syringeToSyringe  = rightSyringe != null && leftSyringe != null;
        bool canTransfer       = syringeToMedicine || syringeToSyringe;

        // Assembly hint — one hand syringe, other hand any non-syringe object
        bool rightHasSyringeAssembler = rightBusy && heldObject.GetComponent<SyringeAssembler>() != null;
        bool leftHasSyringeAssembler  = leftBusy  && leftHeldObject.GetComponent<SyringeAssembler>() != null;
        bool canAssemble = (rightHasSyringeAssembler && leftBusy && leftSyringe == null)
                        || (leftHasSyringeAssembler  && rightBusy && rightSyringe == null);
        string assembleLine = canAssemble ? "[G] Assemble needle onto syringe" : "";

        string transferLine = syringeToSyringe
            ? "[F] Hold to transfer medicine: Left → Right syringe"
            : canTransfer ? "[F] Hold to fill syringe from medicine" : "";

        string ui = (rightBusy && leftBusy) ? rightLine + "\n" + leftLine
                  : rightBusy ? rightLine : leftLine;

        if (canAssemble)  ui += "\n" + assembleLine;
        if (canTransfer)  ui += "\n" + transferLine;
        interactionText.text = ui;
    }
}
