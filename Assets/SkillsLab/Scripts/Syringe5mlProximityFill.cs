using System.Collections;
using UnityEngine;

/// <summary>
/// Attach to the Pointer child of the 5ml syringe.
///
/// Resolves 'inside' and 'fillWater' directly from THIS (Pointer) transform so it
/// never depends on PullSyringe.insideSyringe being pre-wired — that field is null
/// at runtime whenever VRTK controller objects are absent (desktop / editor mode).
///
/// When a MedicineData object enters the trigger sphere:
///   - waits approachDelay seconds (0.3 s) before any movement
///   - runs a one-shot smooth-step ease-in-out pull over animDuration seconds (0.7 s)
///   - locks the plunger at full travel until the vial leaves
///
/// When the vial exits:
///   - eases the plunger back to rest over resetDuration seconds (0.5 s)
///   - clears the one-shot flag so the next approach fires again
///
/// Axis: 'inside' moves along local -Z only. Pointer is rotated 90 degrees on X so
/// local -Z == world +Y (upward pull), matching Syringe20ml exactly.
/// </summary>
public class Syringe5mlProximityFill : MonoBehaviour
{
    [Header("Proximity")]
    [Tooltip("Synced from SphereCollider radius at Start. Edit the collider, not this field.")]
    public float maxProximityDistance = 0.06f;

    [Header("Timing")]
    [Tooltip("Seconds to wait after the vial enters before the pull starts.")]
    public float approachDelay = 0.3f;

    [Tooltip("Duration of the one-shot pull animation in seconds.")]
    public float animDuration = 0.7f;

    [Tooltip("Duration of the smooth plunger reset when the vial leaves.")]
    public float resetDuration = 0.5f;

    private PullSyringe _pull;
    private SphereCollider _trigger;

    // Owned references resolved directly from Pointer children.
    // Never read from PullSyringe.insideSyringe (null at runtime when VRTK absent).
    private Transform _inside;
    private Transform _fillWater;
    private Vector3 _beginPosition;
    private Vector3 _beginPositionWater;

    private GameObject _vialObject;
    private bool _animationFired;
    private Coroutine _pullRoutine;
    private Coroutine _resetRoutine;

    private const string InsideName    = "inside";
    private const string FillWaterName = "fillWater";

    void Start()
    {
        _pull = GetComponentInParent<PullSyringe>();
        if (_pull == null)
        {
            Debug.LogError("[Syringe5ml] PullSyringe not found on any parent. " +
                           "PullSyringe must be on the root Syringe5ml object.");
            enabled = false;
            return;
        }

        _trigger = GetComponent<SphereCollider>();
        if (_trigger == null || !_trigger.isTrigger)
        {
            Debug.LogError("[Syringe5ml] Requires a SphereCollider (isTrigger=true) on this GameObject.");
            enabled = false;
            return;
        }

        maxProximityDistance = _trigger.radius;

        // Search from THIS Pointer transform, not from the root.
        // PullSyringe.FindInChildren runs from root but resolves null at runtime
        // due to a Script Execution Order race — Pointer children are not yet
        // initialised when PullSyringe.Start() fires.
        _inside    = FindInChildren(transform, InsideName);
        _fillWater = FindInChildren(transform, FillWaterName);

        if (_inside == null)
        {
            Debug.LogError($"[Syringe5ml] No child named '{InsideName}' found under " +
                           $"'{transform.name}'. Plunger will not move.");
            enabled = false;
            return;
        }

        _beginPosition      = _inside.localPosition;
        _beginPositionWater = _fillWater != null ? _fillWater.localPosition : Vector3.zero;

        // Back-fill PullSyringe so VR Pulling/Pushing coroutines also work.
        _pull.insideSyringe      = _inside;
        _pull.fillWater          = _fillWater;
        _pull.beginPosition      = _beginPosition;
        _pull.beginPositionWater = _beginPositionWater;

        // Disable physics on the plunger so it cannot resist the animation.
        Rigidbody plungerRb = _inside.GetComponent<Rigidbody>();
        if (plungerRb != null)
        {
            plungerRb.isKinematic = true;
            Debug.Log("[Syringe5ml] Plunger Rigidbody set kinematic — physics disabled.");
        }

        Debug.Log($"[Syringe5ml] Ready — inside='{_inside.name}' at localPos={_beginPosition} " +
                  $"maxMove={_pull.maxMove} triggerRadius={maxProximityDistance}");
    }

    void OnTriggerEnter(Collider other)
    {
        if (!TryGetMedicine(other, out MedicineData med)) return;
        if (_animationFired) return;

        if (_resetRoutine != null) { StopCoroutine(_resetRoutine); _resetRoutine = null; }

        _vialObject = other.gameObject;
        _pull.HasChosen = true;
        _pull.CurrentlCollidingMedicine = med.medicine;

        if (med.medicine != null && !_pull.pulledMedicine.Contains(med.medicine))
            _pull.pulledMedicine.Add(med.medicine);

        _pullRoutine = StartCoroutine(DelayedPull());

        Debug.Log($"[Syringe5ml] '{other.name}' " +
                  $"(layer={LayerMask.LayerToName(other.gameObject.layer)}) " +
                  $"entered — pull in {approachDelay}s.");
    }

    void OnTriggerExit(Collider other)
    {
        if (_vialObject == null || other.gameObject != _vialObject) return;

        if (_pullRoutine != null) { StopCoroutine(_pullRoutine); _pullRoutine = null; }

        _vialObject = null;
        _pull.HasChosen = false;
        _animationFired = false;

        _resetRoutine = StartCoroutine(SmoothReset());
        Debug.Log("[Syringe5ml] Vial left — resetting plunger.");
    }

    /// <summary>Waits approachDelay then drives a one-shot ease-in-out pull to full travel.</summary>
    private IEnumerator DelayedPull()
    {
        yield return new WaitForSeconds(approachDelay);

        _animationFired = true;

        float elapsed     = 0f;
        float startTravel = _beginPosition.z - _inside.localPosition.z;

        while (elapsed < animDuration)
        {
            elapsed += Time.deltaTime;
            float t     = Mathf.Clamp01(elapsed / animDuration);
            float eased = t * t * (3f - 2f * t);   // smooth-step ease-in-out
            ApplyTravel(Mathf.Lerp(startTravel, _pull.maxMove, eased));
            yield return null;
        }

        ApplyTravel(_pull.maxMove);
        _pullRoutine = null;
        Debug.Log("[Syringe5ml] Pull complete — plunger at full travel.");
    }

    /// <summary>Ease-in-out return to rest over resetDuration seconds.</summary>
    private IEnumerator SmoothReset()
    {
        float elapsed     = 0f;
        float startTravel = _beginPosition.z - _inside.localPosition.z;

        while (elapsed < resetDuration)
        {
            elapsed += Time.deltaTime;
            float t     = Mathf.Clamp01(elapsed / resetDuration);
            float eased = t * t * (3f - 2f * t);
            ApplyTravel(Mathf.Lerp(startTravel, 0f, eased));
            yield return null;
        }

        ApplyTravel(0f);
        _resetRoutine = null;
        Debug.Log("[Syringe5ml] Plunger at rest.");
    }

    /// <summary>
    /// Moves 'inside' along local -Z only. X and Y are locked to rest values,
    /// eliminating wobble regardless of parent rotation.
    /// </summary>
    private void ApplyTravel(float travel)
    {
        float clamped = Mathf.Clamp(travel, 0f, _pull.maxMove);

        _inside.localPosition = new Vector3(
            _beginPosition.x,
            _beginPosition.y,
            _beginPosition.z - clamped);

        if (_fillWater != null)
        {
            // ResizeWater accesses lcdCanvas which is null in desktop/editor mode.
            try { _pull.ResizeWater(clamped); }
            catch (System.NullReferenceException) { /* LCD absent — skip */ }
        }
    }

    private static bool TryGetMedicine(Collider col, out MedicineData med)
    {
        med = col.GetComponent<MedicineData>();
        if (med != null) return true;
        // Also check parent — some bottle colliders sit on a child of the MedicineData object.
        if (col.transform.parent != null)
            med = col.transform.parent.GetComponent<MedicineData>();
        return med != null;
    }

    private static Transform FindInChildren(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName) return child;
            Transform found = FindInChildren(child, childName);
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>Current fill in ml based on live plunger travel.</summary>
    public float CurrentVolumeMl
    {
        get
        {
            if (_pull == null || _inside == null) return 0f;
            float travel = _beginPosition.z - _inside.localPosition.z;
            return Mathf.Clamp01(travel / _pull.maxMove) * _pull.syringeValue;
        }
    }
}
