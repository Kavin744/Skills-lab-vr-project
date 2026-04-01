using UnityEngine;

public class DesktopSyringeController : MonoBehaviour
{
    [Header("Syringe Settings")]
    public float fillSpeed = 0.5f;

    [Tooltip("When true, syringe fills automatically while overlapping with a medicine bottle — no key press needed.")]
    public bool autoFillOnProximity = false;

    [Header("Needle Attachment")]
    [Tooltip("Drag the very tip of the needle Transform here.")]
    public Transform needleTip;

    [Tooltip("How deep the needle sinks into the vial rubber cap (metres).")]
    public float insertDepth = 0.008f;

    [Tooltip("How fast the needle snaps to and tracks the vial. Higher = snappier.")]
    public float attachSpeed = 20f;

    private PullSyringe pullSyringeScript;
    private bool isNearMedicine = false;
    private GameObject nearbyMedicine;

    // needle attachment state
    private bool      _needleAttached = false;
    private Rigidbody _rb;

    // saved pose to return to after filling
    private Vector3    _originPos;
    private Quaternion _originRot;
    private bool       _originSaved = false;

    void Start()
    {
        pullSyringeScript = GetComponent<PullSyringe>();
        _rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!IsHeldByPlayer()) return;

        // ── F key held: fill AND attach needle to vial ──────────────────
        if (Input.GetKey(KeyCode.F) && isNearMedicine)
        {
            AttachNeedleToVial();
            FillSyringe();
        }

        // ── F key released: detach needle and return to hand pose ────────
        if (Input.GetKeyUp(KeyCode.F))
        {
            DetachNeedle();
        }

        // ── While attached: track vial every frame so needle stays on cap ─
        if (_needleAttached && nearbyMedicine != null)
            TrackVial(nearbyMedicine);

        // Auto-fill when near medicine, or hold R as manual fallback
        if (isNearMedicine && (autoFillOnProximity || Input.GetKey(KeyCode.R)))
            FillSyringe();
    }

    // ── Snap needle tip onto vial cap and lock there ─────────────────────
    void AttachNeedleToVial()
    {
        if (_needleAttached || nearbyMedicine == null) return;

        // Save original pose so we can return after filling
        if (!_originSaved)
        {
            _originPos   = transform.position;
            _originRot   = transform.rotation;
            _originSaved = true;
        }

        if (_rb != null) _rb.isKinematic = true;
        _needleAttached = true;
    }

    // ── Track vial position every frame (called from Update while attached) ─
    void TrackVial(GameObject vial)
    {
        Collider col = vial.GetComponent<Collider>();
        if (col == null) return;

        // Top centre of the vial cap
        Vector3 vialTop = new Vector3(
            col.bounds.center.x,
            col.bounds.max.y - insertDepth,
            col.bounds.center.z);

        // Rotate syringe so needle points toward vial top
        Vector3 dir = vialTop - transform.position;
        if (dir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
            transform.rotation   = Quaternion.Lerp(
                transform.rotation, targetRot, Time.deltaTime * attachSpeed);
        }

        // Move syringe so needle TIP is exactly on vial top
        if (needleTip != null)
        {
            Vector3 tipOffset    = transform.position - needleTip.position;
            Vector3 targetPos    = vialTop + tipOffset;
            transform.position   = Vector3.Lerp(
                transform.position, targetPos, Time.deltaTime * attachSpeed);
        }
    }

    // ── Release needle, return syringe to original held position ─────────
    void DetachNeedle()
    {
        if (!_needleAttached) return;

        _needleAttached = false;
        _originSaved    = false;

        if (_rb != null) _rb.isKinematic = false;
    }

    /// <summary>Pulls the plunger back, animating the fill visuals via PullSyringe.</summary>
    void FillSyringe()
    {
        if (pullSyringeScript == null || pullSyringeScript.insideSyringe == null) return;

        float distance = pullSyringeScript.beginPosition.z - pullSyringeScript.insideSyringe.localPosition.z;
        if (distance >= pullSyringeScript.maxMove) return;

        pullSyringeScript.insideSyringe.localPosition -= Vector3.forward * fillSpeed * Time.deltaTime;
        distance = pullSyringeScript.beginPosition.z - pullSyringeScript.insideSyringe.localPosition.z;
        pullSyringeScript.ResizeWater(Mathf.Clamp(distance, 0f, pullSyringeScript.maxMove));
    }

    /// <summary>Pushes the plunger forward, draining the syringe visually.</summary>
    void EmptySyringe()
    {
        if (pullSyringeScript == null || pullSyringeScript.insideSyringe == null) return;

        float distance = pullSyringeScript.beginPosition.z - pullSyringeScript.insideSyringe.localPosition.z;
        if (distance <= 0f) return;

        pullSyringeScript.insideSyringe.localPosition += Vector3.forward * fillSpeed * Time.deltaTime;
        distance = pullSyringeScript.beginPosition.z - pullSyringeScript.insideSyringe.localPosition.z;
        pullSyringeScript.ResizeWater(Mathf.Clamp(distance, 0f, pullSyringeScript.maxMove));
    }

    /// <summary>Returns true when this syringe is parented to the player's grab point.</summary>
    bool IsHeldByPlayer()
    {
        Transform t = transform.parent;
        while (t != null)
        {
            if (t.GetComponent<PlayerInteraction>() != null) return true;
            t = t.parent;
        }
        return false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<MedicineData>() != null)
        {
            isNearMedicine = true;
            nearbyMedicine = other.gameObject;
            Debug.Log($"[Syringe] Near medicine: {other.gameObject.name} — auto-filling");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<MedicineData>() != null)
        {
            isNearMedicine = false;
            nearbyMedicine = null;
        }
    }

    /// <summary>
    /// Fills this syringe from a MedicineData source held in the other hand.
    /// Call every frame while the transfer key is held.
    /// </summary>
    public void FillFromSource(MedicineData source)
    {
        if (pullSyringeScript == null || pullSyringeScript.insideSyringe == null) return;

        float distance = pullSyringeScript.beginPosition.z - pullSyringeScript.insideSyringe.localPosition.z;
        if (distance >= pullSyringeScript.maxMove) return;

        pullSyringeScript.insideSyringe.localPosition -= Vector3.forward * fillSpeed * Time.deltaTime;
        distance = pullSyringeScript.beginPosition.z - pullSyringeScript.insideSyringe.localPosition.z;
        pullSyringeScript.ResizeWater(Mathf.Clamp(distance, 0f, pullSyringeScript.maxMove));

        if (!pullSyringeScript.pulledMedicine.Contains(source.medicine))
            pullSyringeScript.pulledMedicine.Add(source.medicine);
    }

    /// <summary>
    /// Transfers medicine FROM a donor syringe INTO this syringe.
    /// The donor's plunger is pushed forward (emptying it) at the same rate
    /// this syringe's plunger is pulled back (filling it).
    /// Call every frame while the transfer key is held.
    /// </summary>
    public bool ReceiveFromSyringe(DesktopSyringeController donor)
    {
        if (pullSyringeScript == null || pullSyringeScript.insideSyringe == null) return false;
        if (donor.pullSyringeScript == null || donor.pullSyringeScript.insideSyringe == null) return false;

        float donorDistance = donor.pullSyringeScript.beginPosition.z
                            - donor.pullSyringeScript.insideSyringe.localPosition.z;
        if (donorDistance <= 0f) return false;

        float myDistance = pullSyringeScript.beginPosition.z
                         - pullSyringeScript.insideSyringe.localPosition.z;
        if (myDistance >= pullSyringeScript.maxMove) return false;

        float delta = fillSpeed * Time.deltaTime;

        // Drain donor
        donor.pullSyringeScript.insideSyringe.localPosition += Vector3.forward * delta;
        float newDonorDistance = donor.pullSyringeScript.beginPosition.z
                               - donor.pullSyringeScript.insideSyringe.localPosition.z;
        donor.pullSyringeScript.ResizeWater(Mathf.Clamp(newDonorDistance, 0f, donor.pullSyringeScript.maxMove));

        // Fill this syringe
        pullSyringeScript.insideSyringe.localPosition -= Vector3.forward * delta;
        float newMyDistance = pullSyringeScript.beginPosition.z
                            - pullSyringeScript.insideSyringe.localPosition.z;
        pullSyringeScript.ResizeWater(Mathf.Clamp(newMyDistance, 0f, pullSyringeScript.maxMove));

        // Copy medicine tracking from donor
        foreach (Medicine med in donor.pullSyringeScript.pulledMedicine)
        {
            if (!pullSyringeScript.pulledMedicine.Contains(med))
                pullSyringeScript.pulledMedicine.Add(med);
        }

        return true;
    }

    /// <summary>Returns the current fill volume read from the PullSyringe plunger position.</summary>
    public float GetCurrentVolume()
    {
        if (pullSyringeScript == null || pullSyringeScript.insideSyringe == null) return 0f;
        float distance = pullSyringeScript.beginPosition.z - pullSyringeScript.insideSyringe.localPosition.z;
        return (distance / pullSyringeScript.maxMove) * pullSyringeScript.syringeValue;
    }
}
