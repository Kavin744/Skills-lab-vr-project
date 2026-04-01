using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// CeilingLightAndVentPlacer
/// -------------------------
/// Attach this script to any empty GameObject in your scene.
/// Configure the settings in the Inspector, then click
/// "Place Lights & Vents" in the Inspector (Editor button) or
/// call PlaceLightsAndVents() at runtime.
///
/// HOW TO USE:
/// 1. Create an empty GameObject (e.g. "CeilingPlacer")
/// 2. Attach this script to it
/// 3. Set Corridor Start and End points in the Inspector
/// 4. Adjust settings to match your corridor
/// 5. Click "Place Lights & Vents" button in Inspector
/// </summary>
public class CeilingLightAndVentPlacer : MonoBehaviour
{
    [Header("Corridor Settings")]
    [Tooltip("World position where the corridor starts")]
    public Vector3 corridorStart = new Vector3(0, 0, 0);

    [Tooltip("World position where the corridor ends")]
    public Vector3 corridorEnd = new Vector3(0, 0, 20f);

    [Tooltip("Height of the ceiling (Y position)")]
    public float ceilingHeight = 3.0f;

    [Tooltip("How far apart each light+vent pair is placed")]
    public float spacingInterval = 3.5f;

    // ─────────────────────────────────────────
    [Header("Light Panel Settings")]
    [Tooltip("Size of the emissive light panel mesh (X, Y, Z)")]
    public Vector3 lightPanelSize = new Vector3(0.9f, 0.02f, 0.5f);

    [Tooltip("Emission color of the light panel")]
    public Color lightEmissionColor = new Color(1f, 0.97f, 0.88f);

    [Tooltip("Emission intensity multiplier")]
    public float emissionIntensity = 2.5f;

    [Tooltip("Area light intensity (baked). Set to 0 to use Spot Light instead.")]
    public float areaLightIntensity = 3f;

    [Tooltip("Color of the actual light source")]
    public Color lightColor = new Color(1f, 0.97f, 0.88f);

    // ─────────────────────────────────────────
    [Header("AC Vent Settings")]
    [Tooltip("Size of the AC vent mesh (X, Y, Z)")]
    public Vector3 ventSize = new Vector3(0.5f, 0.02f, 0.35f);

    [Tooltip("Base color of the vent grille")]
    public Color ventColor = new Color(0.75f, 0.75f, 0.75f);

    [Tooltip("Offset along corridor direction from light to vent")]
    public float ventOffsetFromLight = 1.5f;

    // ─────────────────────────────────────────
    [Header("Parent Containers (auto-created if empty)")]
    public Transform lightsParent;
    public Transform ventsParent;

    // ─────────────────────────────────────────

    public void PlaceLightsAndVents()
    {
        // Clean up previous placements
        ClearPrevious();

        // Create parent containers if not assigned
        if (lightsParent == null)
        {
            GameObject lp = new GameObject("--- Ceiling Lights ---");
            lightsParent = lp.transform;
        }
        if (ventsParent == null)
        {
            GameObject vp = new GameObject("--- AC Vents ---");
            ventsParent = vp.transform;
        }

        Vector3 direction = (corridorEnd - corridorStart).normalized;
        float totalLength = Vector3.Distance(corridorStart, corridorEnd);
        int count = Mathf.FloorToInt(totalLength / spacingInterval);

        for (int i = 0; i <= count; i++)
        {
            float t = i * spacingInterval;
            Vector3 basePos = corridorStart + direction * t;
            basePos.y = ceilingHeight;

            // ── Place Light Panel ──
            CreateLightPanel(basePos, i);

            // ── Place AC Vent ──
            Vector3 ventPos = basePos + direction * ventOffsetFromLight;
            ventPos.y = ceilingHeight;
            CreateACVent(ventPos, i);
        }

        Debug.Log($"[CeilingPlacer] Placed {count + 1} light panels and {count + 1} AC vents.");
    }

    // ─────────────────────────────────────────
    private void CreateLightPanel(Vector3 position, int index)
    {
        // Parent object
        GameObject panel = new GameObject($"LightPanel_{index:D2}");
        panel.transform.position = position;
        panel.transform.SetParent(lightsParent);

        // Emissive mesh
        GameObject mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mesh.name = "Panel_Mesh";
        mesh.transform.SetParent(panel.transform);
        mesh.transform.localPosition = Vector3.zero;
        mesh.transform.localScale = lightPanelSize;

        // Material with emission
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = Color.white;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", lightEmissionColor * emissionIntensity);
        mesh.GetComponent<Renderer>().material = mat;

        // Remove collider from decorative mesh
        Destroy(mesh.GetComponent<Collider>());

        // Actual Light (Area or Spot)
        GameObject lightGO = new GameObject("AreaLight");
        lightGO.transform.SetParent(panel.transform);
        lightGO.transform.localPosition = new Vector3(0, -0.05f, 0);
        lightGO.transform.localRotation = Quaternion.Euler(90, 0, 0);

        Light light = lightGO.AddComponent<Light>();

#if UNITY_EDITOR
        light.type = LightType.Rectangle;
        light.areaSize = new Vector2(lightPanelSize.x, lightPanelSize.z);
#else
        // Area lights not available at runtime — use SpotLight fallback
        light.type = LightType.Spot;
        light.spotAngle = 90f;
        light.range = ceilingHeight * 2f;
#endif

        light.color = lightColor;
        light.intensity = areaLightIntensity;
        light.shadows = LightShadows.Soft;
    }

    // ─────────────────────────────────────────
    private void CreateACVent(Vector3 position, int index)
    {
        GameObject vent = new GameObject($"ACVent_{index:D2}");
        vent.transform.position = position;
        vent.transform.SetParent(ventsParent);

        // Main vent body
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Vent_Body";
        body.transform.SetParent(vent.transform);
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = ventSize;
        Destroy(body.GetComponent<Collider>());

        // Vent material
        Material ventMat = new Material(Shader.Find("Standard"));
        ventMat.color = ventColor;
        ventMat.SetFloat("_Metallic", 0.3f);
        ventMat.SetFloat("_Glossiness", 0.4f);
        body.GetComponent<Renderer>().material = ventMat;

        // Vent grille slats (5 thin horizontal bars)
        CreateVentSlats(vent.transform);

        // Optional: Particle system for airflow
        CreateAirflowParticles(vent.transform);
    }

    // ─────────────────────────────────────────
    private void CreateVentSlats(Transform parent)
    {
        int slatCount = 5;
        float slatSpacing = ventSize.z / (slatCount + 1);

        for (int s = 0; s < slatCount; s++)
        {
            GameObject slat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slat.name = $"Slat_{s}";
            slat.transform.SetParent(parent);

            float zOffset = -ventSize.z / 2f + slatSpacing * (s + 1);
            slat.transform.localPosition = new Vector3(0, -0.015f, zOffset);
            slat.transform.localScale = new Vector3(ventSize.x * 0.9f, 0.015f, 0.02f);

            Destroy(slat.GetComponent<Collider>());

            Material slatMat = new Material(Shader.Find("Standard"));
            slatMat.color = new Color(0.55f, 0.55f, 0.55f);
            slat.GetComponent<Renderer>().material = slatMat;
        }
    }

    // ─────────────────────────────────────────
    private void CreateAirflowParticles(Transform parent)
    {
        GameObject psGO = new GameObject("Airflow_Particles");
        psGO.transform.SetParent(parent);
        psGO.transform.localPosition = new Vector3(0, -0.05f, 0);

        ParticleSystem ps = psGO.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startSpeed = 0.6f;
        main.startSize = 0.04f;
        main.startLifetime = 2.5f;
        main.startColor = new Color(1f, 1f, 1f, 0.15f);
        main.maxParticles = 40;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 10f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(ventSize.x * 0.8f, 0.01f, ventSize.z * 0.8f);

        var velocityOverLifetime = ps.velocityOverLifetime;
        velocityOverLifetime.enabled = true;
        velocityOverLifetime.space = ParticleSystemSimulationSpace.Local;
        velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(-0.5f);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0.15f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = gradient;
    }

    // ─────────────────────────────────────────
    public void ClearPrevious()
    {
        if (lightsParent != null)
        {
            DestroyImmediate(lightsParent.gameObject);
            lightsParent = null;
        }
        if (ventsParent != null)
        {
            DestroyImmediate(ventsParent.gameObject);
            ventsParent = null;
        }
    }
}

// ─────────────────────────────────────────────────────────
// Custom Inspector Button (Editor only)
// ─────────────────────────────────────────────────────────
#if UNITY_EDITOR
[CustomEditor(typeof(CeilingLightAndVentPlacer))]
public class CeilingLightAndVentPlacerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CeilingLightAndVentPlacer placer = (CeilingLightAndVentPlacer)target;

        EditorGUILayout.Space(10);

        GUI.backgroundColor = new Color(0.4f, 0.85f, 0.4f);
        if (GUILayout.Button("▶  Place Lights & Vents", GUILayout.Height(36)))
        {
            placer.PlaceLightsAndVents();
        }

        GUI.backgroundColor = new Color(0.9f, 0.4f, 0.4f);
        if (GUILayout.Button("✕  Clear All", GUILayout.Height(28)))
        {
            placer.ClearPrevious();
        }

        GUI.backgroundColor = Color.white;
    }
}
#endif
