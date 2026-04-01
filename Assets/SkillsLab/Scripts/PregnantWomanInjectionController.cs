using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages keyboard-triggered injection interactions on the pregnant woman model.
/// Attach to a dedicated empty GameObject named "PregnantWomanInjectionController".
///
/// Keys Z/X/C/V/B/N/M/L trigger each specific zone.
/// Key I triggers the nearest non-animating zone to the syringe body.
/// </summary>
public class PregnantWomanInjectionController : MonoBehaviour
{
    [System.Serializable]
    public class InjectionZoneEntry
    {
        public string zoneName;
        public KeyCode triggerKey;
        public InjectionZone zone;
        public string feedbackLabel;
        [HideInInspector] public bool isAnimating;
    }

    [Header("Injection Zones")]
    public InjectionZoneEntry[] zones = new InjectionZoneEntry[8];

    [Header("Syringe")]
    [Tooltip("The syringe body Transform that travels toward injection zones.")]
    public Transform syringeBody;

    [Tooltip("The InsideSyringe_1 plunger Transform.")]
    public Transform plunger;

    [Tooltip("Distance the plunger moves down its local Y axis on injection.")]
    public float plungerPushDistance = 0.05f;

    [Header("Timings (seconds)")]
    public float moveInDuration  = 0.5f;
    public float dwellDuration   = 0.3f;
    public float moveOutDuration = 0.5f;

    [Header("UI Feedback")]
    public Text feedbackText;

    private const KeyCode ProximityInjectKey = KeyCode.I;

    private Vector3 _syringeOrigin;
    private Vector3 _plungerOrigin;

    private static readonly Color StandardColor = new Color(1f, 0f, 0f, 0.78f);
    private static readonly Color SnapColor     = new Color(1f, 0f, 0f, 1f);

    void Start()
    {
        if (syringeBody  != null) _syringeOrigin = syringeBody.position;
        if (plunger      != null) _plungerOrigin = plunger.localPosition;
        if (feedbackText != null) feedbackText.gameObject.SetActive(false);
    }

    void Update()
    {
        // Per-zone dedicated keys
        foreach (InjectionZoneEntry entry in zones)
        {
            if (entry.isAnimating)                   continue;
            if (entry.zone == null)                  continue;
            if (!Input.GetKeyDown(entry.triggerKey)) continue;

            StartCoroutine(RunInjection(entry));
        }

        // I key — inject the nearest zone to the syringe body
        if (Input.GetKeyDown(ProximityInjectKey))
            TryInjectNearest();
    }

    /// <summary>
    /// Finds the closest non-animating zone to the syringe body and
    /// triggers its full injection sequence.
    /// </summary>
    private void TryInjectNearest()
    {
        if (syringeBody == null) return;

        InjectionZoneEntry nearest     = null;
        float              nearestDist = float.MaxValue;

        foreach (InjectionZoneEntry entry in zones)
        {
            if (entry.isAnimating) continue;
            if (entry.zone == null) continue;

            float dist = Vector3.Distance(syringeBody.position, entry.zone.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest     = entry;
            }
        }

        if (nearest != null)
            StartCoroutine(RunInjection(nearest));
    }

    private IEnumerator RunInjection(InjectionZoneEntry entry)
    {
        entry.isAnimating = true;

        ShowLabel(entry.feedbackLabel);
        SetZoneColor(entry.zone, SnapColor);

        Vector3 targetPosition = entry.zone.transform.position;

        if (syringeBody != null)
            yield return StartCoroutine(MoveSyringe(_syringeOrigin, targetPosition, moveInDuration));

        yield return StartCoroutine(PushPlunger(dwellDuration));

        if (syringeBody != null)
            yield return StartCoroutine(MoveSyringe(targetPosition, _syringeOrigin, moveOutDuration));

        SetZoneColor(entry.zone, StandardColor);
        ResetPlunger();
        HideLabel();

        entry.isAnimating = false;
    }

    private IEnumerator MoveSyringe(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            syringeBody.position = Vector3.Lerp(from, to, EaseInOut(Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }
        syringeBody.position = to;
    }

    private IEnumerator PushPlunger(float duration)
    {
        if (plunger == null) { yield return new WaitForSeconds(duration); yield break; }

        Vector3 from    = _plungerOrigin;
        Vector3 target  = _plungerOrigin + new Vector3(0f, -plungerPushDistance, 0f);
        float   elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            plunger.localPosition = Vector3.Lerp(from, target, EaseInOut(Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }
        plunger.localPosition = target;
    }

    private void SetZoneColor(InjectionZone zone, Color color)
    {
        MeshRenderer r = zone.GetComponentInChildren<MeshRenderer>();
        if (r != null) r.material.color = color;
    }

    private void ResetPlunger()
    {
        if (plunger != null) plunger.localPosition = _plungerOrigin;
    }

    private void ShowLabel(string text)
    {
        if (feedbackText == null) return;
        feedbackText.text = text;
        feedbackText.gameObject.SetActive(true);
    }

    private void HideLabel()
    {
        if (feedbackText == null) return;
        feedbackText.gameObject.SetActive(false);
    }

    /// <summary>Smooth-step ease-in-out: 3t^2 - 2t^3</summary>
    private static float EaseInOut(float t) => t * t * (3f - 2f * t);
}
