using UnityEngine;

/// <summary>
/// Attach to the Pointer child of the 50 ml syringe prefab.
/// When a MedicineData object enters the tip's SphereCollider (isTrigger),
/// the liquid and plunger animate via the parent PullSyringe — identical
/// behaviour to the 1.5 ml syringe, scaled to the 50 ml barrel.
/// The 1.5 ml syringe and DesktopSyringeController are never modified.
/// </summary>
public class LargeSyringeProximityFill : MonoBehaviour
{
    [Header("Fill Settings")]
    [Tooltip("Units/second the plunger travels while filling. Matches PullSyringe.speed = 0.025.")]
    public float fillSpeed = 0.025f;

    [Tooltip("Auto-fill while vial is in range. If false, hold F instead.")]
    public bool autoFillOnProximity = true;

    private PullSyringe _pull;
    private bool        _vialInRange;
    private GameObject  _vialSource;
    private bool        _wasFilling;

    void Start()
    {
        _pull = GetComponentInParent<PullSyringe>();
        if (_pull == null)
        {
            Debug.LogError("[LargeSyringeProximityFill] PullSyringe not found on parent. " +
                           "Attach this script to the Pointer child of the 50 ml syringe.");
            enabled = false;
            return;
        }

        // Guard: PullSyringe.Start() sets beginPosition, but VRTK may skip it if controllers
        // are absent. Re-cache here so Fill() always has a valid origin.
        if (_pull.insideSyringe != null && _pull.beginPosition == Vector3.zero)
            _pull.beginPosition = _pull.insideSyringe.localPosition;

        if (_pull.fillWater != null && _pull.beginPositionWater == Vector3.zero)
            _pull.beginPositionWater = _pull.fillWater.localPosition;
    }

    void Update()
    {
        bool shouldFill = _vialInRange && (autoFillOnProximity || Input.GetKey(KeyCode.F));

        if (shouldFill)
        {
            Fill();
            _wasFilling = true;
        }
        else if (_wasFilling)
        {
            // Requirement 5: vial separated mid-fill — pause by stopping the advance.
            _wasFilling = false;
            Debug.Log("[LargeSyringe] Vial separated — fill paused at " +
                      CurrentVolumeMl.ToString("F1") + " ml.");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        MedicineData med = other.GetComponent<MedicineData>();
        if (med == null) return;

        _vialInRange = true;
        _vialSource  = other.gameObject;

        // Mirror DirectionAttraction's medicine-vial branch: register medicine and mark chosen.
        if (med.medicine != null && !_pull.pulledMedicine.Contains(med.medicine))
            _pull.pulledMedicine.Add(med.medicine);

        _pull.HasChosen                  = true;
        _pull.CurrentlCollidingMedicine  = med.medicine;

        Debug.Log($"[LargeSyringe] Vial in range: '{other.gameObject.name}' — auto-filling.");
    }

    void OnTriggerExit(Collider other)
    {
        // Guard against false resets from unrelated colliders exiting.
        if (other.gameObject != _vialSource) return;

        _vialInRange     = false;
        _vialSource      = null;
        _pull.HasChosen  = false;

        Debug.Log("[LargeSyringe] Vial out of range — fill stopped.");
    }

    /// <summary>
    /// Advances the plunger one frame, clamps to maxMove, then delegates to
    /// PullSyringe.ResizeWater() which owns the liquid scale, LCD text, and haptics.
    /// </summary>
    private void Fill()
    {
        if (_pull.insideSyringe == null || _pull.fillWater == null) return;

        float distance = _pull.beginPosition.z - _pull.insideSyringe.localPosition.z;

        // Requirement 4: hard cap — never exceed maxMove (= 50 ml).
        if (distance >= _pull.maxMove) return;

        _pull.insideSyringe.localPosition -= Vector3.forward * fillSpeed * Time.deltaTime;

        float clamped = Mathf.Clamp(
            _pull.beginPosition.z - _pull.insideSyringe.localPosition.z,
            0f,
            _pull.maxMove);

        _pull.ResizeWater(clamped);
    }

    /// <summary>Returns the current fill volume in ml.</summary>
    public float CurrentVolumeMl
    {
        get
        {
            if (_pull == null || _pull.insideSyringe == null) return 0f;
            float d = _pull.beginPosition.z - _pull.insideSyringe.localPosition.z;
            return Mathf.Clamp01(d / _pull.maxMove) * _pull.syringeValue;
        }
    }
}
