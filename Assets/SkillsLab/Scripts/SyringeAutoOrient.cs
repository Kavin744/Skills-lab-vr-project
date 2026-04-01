using System.Collections;
using UnityEngine;

/// <summary>
/// Attach to Syringe10ml root (alongside Syringe10mlProximityFill).
///
/// When vial enters the trigger:
///   - Rotates needle to point toward the vial cap
///   - Moves needle tip to TOUCH the vial cap
///   - TRACKS the vial every frame (even if held in hand and moving)
/// When vial leaves:
///   - Smoothly returns syringe to original position and rotation
/// </summary>
public class SyringeAutoOrient : MonoBehaviour
{
    [Header("Needle Tip")]
    [Tooltip("Drag the very tip of the needle Transform here.")]
    public Transform needleTip;

    [Header("Needle Depth")]
    [Tooltip("How far the needle tip sinks into the vial cap (metres). 0 = just touching.")]
    public float insertDepth = 0.01f;

    [Header("Tracking")]
    [Tooltip("How fast the needle follows the vial while held in hand. Higher = snappier.")]
    public float trackingSpeed = 15f;

    [Header("Speed")]
    public float snapDuration  = 0.3f;
    public float resetDuration = 0.3f;

    // ── private ───────────────────────────────────────────────────────────
    private Vector3    _originPos;
    private Quaternion _originRot;
    private Rigidbody  _rb;

    private Coroutine  _snapRoutine;
    private Coroutine  _resetRoutine;

    private Transform  _vialTransform;   // live reference — updates every frame
    private bool       _isFilling = false;

    void Start()
    {
        _originPos = transform.position;
        _originRot = transform.rotation;
        _rb        = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // ── While filling: track the vial every single frame ──────────────
        if (!_isFilling || _vialTransform == null) return;

        // Direction from needle tip to vial top centre
        Vector3 vialTop = GetVialTop(_vialTransform);

        // Rotate syringe so needle points toward vial top
        Vector3 tipToVial = vialTop - transform.position;
        if (tipToVial != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(tipToVial.normalized) 
                                   * Quaternion.Euler(0f, 0f, 0f);
            transform.rotation = Quaternion.Lerp(
                transform.rotation, targetRot, Time.deltaTime * trackingSpeed);
        }

        // Move syringe root so needle tip touches vial top
        if (needleTip != null)
        {
            Vector3 tipOffset   = transform.position - needleTip.position;
            Vector3 targetPos   = vialTop + tipOffset + 
                                  (transform.position - needleTip.position).normalized * insertDepth;
            transform.position  = Vector3.Lerp(
                transform.position, targetPos, Time.deltaTime * trackingSpeed);
        }
    }

    // ── Vial enters trigger ───────────────────────────────────────────────
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<MedicineData>() == null) return;
        if (_isFilling) return;

        if (_resetRoutine != null) { StopCoroutine(_resetRoutine); _resetRoutine = null; }
        if (_snapRoutine  != null) { StopCoroutine(_snapRoutine);  _snapRoutine  = null; }

        _vialTransform = other.transform;
        _snapRoutine   = StartCoroutine(SnapToVial(other));
    }

    // ── Vial exits trigger ────────────────────────────────────────────────
    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<MedicineData>() == null) return;

        _isFilling     = false;
        _vialTransform = null;

        if (_snapRoutine  != null) { StopCoroutine(_snapRoutine);  _snapRoutine  = null; }
        if (_resetRoutine != null) { StopCoroutine(_resetRoutine); _resetRoutine = null; }

        _resetRoutine = StartCoroutine(ReturnToOrigin());
    }

    // ── Initial snap animation onto vial ─────────────────────────────────
    private IEnumerator SnapToVial(Collider vialCollider)
    {
        if (_rb != null) _rb.isKinematic = true;

        Vector3    fromPos = transform.position;
        Quaternion fromRot = transform.rotation;

        float elapsed = 0f;
        while (elapsed < snapDuration)
        {
            elapsed += Time.deltaTime;
            float t = EaseInOut(Mathf.Clamp01(elapsed / snapDuration));

            // Recalculate every frame so it tracks moving vial even during snap
            Vector3 vialTop = GetVialTop(vialCollider.transform);

            // Rotation: needle points toward vial top
            Vector3 dir = (vialTop - transform.position);
            Quaternion targetRot = dir != Vector3.zero
                ? Quaternion.LookRotation(dir.normalized)
                : fromRot;

            // Position: needle tip touches vial top
            Vector3 targetPos = fromPos;
            if (needleTip != null)
            {
                Vector3 tipOffset = transform.position - needleTip.position;
                targetPos = vialTop + tipOffset;
            }

            transform.rotation = Quaternion.Slerp(fromRot, targetRot, t);
            transform.position = Vector3.Lerp(fromPos, targetPos, t);

            yield return null;
        }

        _isFilling   = true; // now Update() takes over tracking
        _snapRoutine = null;
    }

    // ── Smooth return to original pose ────────────────────────────────────
    private IEnumerator ReturnToOrigin()
    {
        Vector3    fromPos = transform.position;
        Quaternion fromRot = transform.rotation;
        float elapsed = 0f;

        while (elapsed < resetDuration)
        {
            elapsed += Time.deltaTime;
            float t = EaseInOut(Mathf.Clamp01(elapsed / resetDuration));
            transform.position = Vector3.Lerp(fromPos, _originPos, t);
            transform.rotation = Quaternion.Slerp(fromRot, _originRot, t);
            yield return null;
        }

        transform.position = _originPos;
        transform.rotation = _originRot;
        if (_rb != null) _rb.isKinematic = false;
        _resetRoutine = null;
    }

    // ── Get top centre of vial ────────────────────────────────────────────
    private Vector3 GetVialTop(Transform vial)
    {
        Collider col = vial.GetComponent<Collider>();
        if (col != null)
            return new Vector3(col.bounds.center.x, col.bounds.max.y, col.bounds.center.z);
        return vial.position + Vector3.up * 0.05f;
    }

    private static float EaseInOut(float t) => t * t * (3f - 2f * t);

    // ── Scene gizmo: cyan dot on needle tip ───────────────────────────────
    void OnDrawGizmosSelected()
    {
        if (needleTip == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(needleTip.position, 0.005f);
        Gizmos.DrawLine(transform.position, needleTip.position);
    }
}
