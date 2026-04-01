using System.Collections;
using UnityEngine;

/// <summary>
/// Attach to the Pointer child of the 10ml syringe.
///
/// When a MedicineData object enters the trigger sphere:
///   - waits approachDelay seconds (0.3 s default) before any movement
///   - runs a one-shot ease-in-out pull over animDuration seconds (0.7 s)
///   - locks the plunger at full travel until the vial leaves
///
/// When the vial exits:
///   - smoothly returns the plunger to rest over resetDuration seconds (0.5 s)
///   - clears the one-shot lock so the next approach fires again
///
/// Axis convention: insideSyringe moves along local -Z only.
/// Pointer is rotated 90 degrees on X so local -Z == world +Y (upward pull).
/// Physics on the plunger is forced kinematic at Start to prevent resistance.
/// </summary>
public class Syringe10mlProximityFill : MonoBehaviour
{
    [Header("Proximity")]
    [Tooltip("Synced from SphereCollider radius at Start. Edit the collider radius, not this field.")]
    public float maxProximityDistance = 1.75f;

    [Header("Timing")]
    [Tooltip("Seconds to wait after vial enters the trigger before the pull animation starts.")]
    public float approachDelay = 0.3f;

    [Tooltip("Duration of the one-shot pull animation in seconds.")]
    public float animDuration = 0.7f;

    [Tooltip("Duration of the smooth plunger reset when the vial leaves.")]
    public float resetDuration = 0.5f;

    private PullSyringe _pull;
    private SphereCollider _trigger;

    private GameObject _vialObject;
    private bool _animationFired;

    private Coroutine _pullRoutine;
    private Coroutine _resetRoutine;

    void Start()
    {
        _pull = GetComponentInParent<PullSyringe>();
        if (_pull == null)
        {
            Debug.LogError("[Syringe10mlProximityFill] PullSyringe not found on any parent. " +
                           "PullSyringe must be on the root Syringe10ml object.");
            enabled = false;
            return;
        }

        _trigger = GetComponent<SphereCollider>();
        if (_trigger == null || !_trigger.isTrigger)
        {
            Debug.LogError("[Syringe10mlProximityFill] Requires a SphereCollider (isTrigger = true) " +
                           "on the same GameObject.");
            enabled = false;
            return;
        }

        maxProximityDistance = _trigger.radius;

        // Force the plunger Rigidbody kinematic so physics cannot resist the animation.
        if (_pull.insideSyringe != null)
        {
            Rigidbody plungerRb = _pull.insideSyringe.GetComponent<Rigidbody>();
            if (plungerRb != null)
            {
                plungerRb.isKinematic = true;
                Debug.Log("[Syringe10ml] Plunger Rigidbody set kinematic — physics disabled.");
            }
        }

        // Re-cache plunger origins if PullSyringe.Start() already ran before this.
        if (_pull.insideSyringe != null && _pull.beginPosition == Vector3.zero)
            _pull.beginPosition = _pull.insideSyringe.localPosition;
        if (_pull.fillWater != null && _pull.beginPositionWater == Vector3.zero)
            _pull.beginPositionWater = _pull.fillWater.localPosition;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!TryGetMedicine(other, out MedicineData med)) return;
        if (_animationFired) return;

        if (_resetRoutine != null)
        {
            StopCoroutine(_resetRoutine);
            _resetRoutine = null;
        }

        _vialObject = other.gameObject;
        _pull.HasChosen = true;
        _pull.CurrentlCollidingMedicine = med.medicine;

        if (med.medicine != null && !_pull.pulledMedicine.Contains(med.medicine))
            _pull.pulledMedicine.Add(med.medicine);

        _pullRoutine = StartCoroutine(DelayedPull());

        Debug.Log($"[Syringe10ml] '{other.name}' in range — pull starts in {approachDelay}s.");
    }

    void OnTriggerExit(Collider other)
    {
        if (_vialObject == null || other.gameObject != _vialObject) return;

        if (_pullRoutine != null)
        {
            StopCoroutine(_pullRoutine);
            _pullRoutine = null;
        }

        _vialObject = null;
        _pull.HasChosen = false;
        _animationFired = false;

        _resetRoutine = StartCoroutine(SmoothReset());

        Debug.Log("[Syringe10ml] Vial left — resetting plunger.");
    }

    /// <summary>
    /// Waits approachDelay then drives a single ease-in-out pull to full travel.
    /// Sets _animationFired before the loop so any re-entry is a no-op.
    /// </summary>
    private IEnumerator DelayedPull()
    {
        yield return new WaitForSeconds(approachDelay);

        if (_pull.insideSyringe == null)
        {
            Debug.LogWarning("[Syringe10ml] insideSyringe is null — pull aborted. " +
                             "Ensure PullSyringe is on the root and a child named 'inside' exists.");
            yield break;
        }

        _animationFired = true;

        float elapsed      = 0f;
        float startTravel  = _pull.beginPosition.z - _pull.insideSyringe.localPosition.z;
        float targetTravel = _pull.maxMove;

        while (elapsed < animDuration)
        {
            elapsed += Time.deltaTime;
            float t     = Mathf.Clamp01(elapsed / animDuration);
            float eased = t * t * (3f - 2f * t);
            ApplyTravel(Mathf.Lerp(startTravel, targetTravel, eased));
            yield return null;
        }

        ApplyTravel(targetTravel);
        _pullRoutine = null;

        Debug.Log("[Syringe10ml] Pull complete — plunger at full travel.");
    }

    /// <summary>
    /// Ease-in-out return to rest over resetDuration seconds.
    /// Starts from current plunger position so interrupted pulls reset cleanly.
    /// </summary>
    private IEnumerator SmoothReset()
    {
        if (_pull.insideSyringe == null) yield break;

        float elapsed     = 0f;
        float startTravel = _pull.beginPosition.z - _pull.insideSyringe.localPosition.z;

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

        Debug.Log("[Syringe10ml] Plunger at rest.");
    }

    /// <summary>
    /// Writes plunger position along local -Z only — X and Y locked to beginPosition.
    /// Single-axis constraint eliminates wobble regardless of parent rotation.
    /// </summary>
    private void ApplyTravel(float travel)
    {
        float clamped = Mathf.Clamp(travel, 0f, _pull.maxMove);

        _pull.insideSyringe.localPosition = new Vector3(
            _pull.beginPosition.x,
            _pull.beginPosition.y,
            _pull.beginPosition.z - clamped);

        if (_pull.fillWater != null)
        {
            try { _pull.ResizeWater(clamped); }
            catch (System.NullReferenceException) { /* LCD absent in desktop/editor mode */ }
        }
    }

    private static bool TryGetMedicine(Collider col, out MedicineData med)
    {
        med = col.GetComponent<MedicineData>();
        return med != null;
    }

    /// <summary>Current fill in ml based on live plunger travel.</summary>
    public float CurrentVolumeMl
    {
        get
        {
            if (_pull == null || _pull.insideSyringe == null) return 0f;
            float travel = _pull.beginPosition.z - _pull.insideSyringe.localPosition.z;
            return Mathf.Clamp01(travel / _pull.maxMove) * _pull.syringeValue;
        }
    }
}
