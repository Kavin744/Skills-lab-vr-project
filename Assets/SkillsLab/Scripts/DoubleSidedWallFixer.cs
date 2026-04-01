using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// DoubleSidedWallFixer
/// ---------------------
/// Attach this to any GameObject in your scene.
/// Click "Fix All Walls (Double-Sided)" in the Inspector.
///
/// This script disables backface culling on wall materials
/// so they are visible from both inside AND outside.
///
/// HOW TO USE:
/// 1. Attach this script to any empty GameObject
/// 2. Assign your wall GameObjects to the "Wall Objects" list
///    OR check "Auto Find By Tag" and tag your walls as "Wall"
/// 3. Click "Fix All Walls (Double-Sided)" in Inspector
/// </summary>
public class DoubleSidedWallFixer : MonoBehaviour
{
    [Header("Wall Selection")]
    [Tooltip("Drag your wall GameObjects here")]
    public List<GameObject> wallObjects = new List<GameObject>();

    [Tooltip("Auto-find all objects tagged 'Wall' in the scene")]
    public bool autoFindByTag = false;

    [Tooltip("Auto-find all objects with 'wall' in their name (case insensitive)")]
    public bool autoFindByName = true;

    [Header("Fix Settings")]
    [Tooltip("Disable backface culling to make walls visible from both sides")]
    public bool disableBackfaceCulling = true;

    [Tooltip("Also fix any child objects of walls")]
    public bool includeChildren = true;

    // Track fixed materials to avoid duplicates
    private List<Material> fixedMaterials = new List<Material>();

    // ─────────────────────────────────────────
    public void FixAllWalls()
    {
        fixedMaterials.Clear();
        int fixedCount = 0;

        List<GameObject> targets = new List<GameObject>();

        // Add manually assigned walls
        foreach (var obj in wallObjects)
        {
            if (obj != null) targets.Add(obj);
        }

        // Auto-find by tag
        if (autoFindByTag)
        {
            GameObject[] tagged = GameObject.FindGameObjectsWithTag("Wall");
            targets.AddRange(tagged);
            Debug.Log($"[WallFixer] Found {tagged.Length} objects tagged 'Wall'");
        }

        // Auto-find by name
        if (autoFindByName)
        {
            Renderer[] allRenderers = FindObjectsOfType<Renderer>();
            foreach (Renderer r in allRenderers)
            {
                if (r.gameObject.name.ToLower().Contains("wall"))
                {
                    if (!targets.Contains(r.gameObject))
                        targets.Add(r.gameObject);
                }
            }
        }

        if (targets.Count == 0)
        {
            Debug.LogWarning("[WallFixer] No wall objects found! " +
                "Please assign walls manually or enable Auto Find options.");
            return;
        }

        // Process each wall
        foreach (GameObject wall in targets)
        {
            if (wall == null) continue;

            Renderer[] renderers = includeChildren
                ? wall.GetComponentsInChildren<Renderer>()
                : new Renderer[] { wall.GetComponent<Renderer>() };

            foreach (Renderer r in renderers)
            {
                if (r == null) continue;

                Material[] mats = r.sharedMaterials;
                Material[] newMats = new Material[mats.Length];

                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null) continue;

                    // Create a unique instance so we don't affect other objects
                    Material fixedMat = new Material(mats[i]);
                    fixedMat.name = mats[i].name + "_DoubleSided";

                    ApplyDoubleSided(fixedMat);

                    newMats[i] = fixedMat;
                    fixedMaterials.Add(fixedMat);
                    fixedCount++;
                }

                r.sharedMaterials = newMats;
            }
        }

        Debug.Log($"[WallFixer] ✅ Fixed {fixedCount} materials on {targets.Count} wall objects.");

#if UNITY_EDITOR
        EditorUtility.DisplayDialog(
            "Wall Fixer Complete",
            $"Fixed {fixedCount} materials across {targets.Count} wall objects.\n\nWalls should now be visible from both sides!",
            "OK"
        );
#endif
    }

    // ─────────────────────────────────────────
    private void ApplyDoubleSided(Material mat)
    {
        if (disableBackfaceCulling)
        {
            // Disable backface culling (0 = Off, 1 = Front, 2 = Back)
            mat.SetInt("_Cull", 0);

            // Handle different render pipelines
            string shaderName = mat.shader.name.ToLower();

            if (shaderName.Contains("universal") || shaderName.Contains("urp") || shaderName.Contains("lit"))
            {
                // URP shader
                mat.SetFloat("_CullMode", 0);
                mat.SetFloat("_Cull", 0);
                mat.EnableKeyword("_DOUBLESIDED_ON");
            }
            else if (shaderName.Contains("hdrp") || shaderName.Contains("high definition"))
            {
                // HDRP shader
                mat.SetFloat("_CullMode", 0);
                mat.SetFloat("_CullModeForward", 0);
                mat.EnableKeyword("_DOUBLESIDED_ON");
            }
            else
            {
                // Built-in Standard shader
                mat.SetInt("_Cull", 0); // UnityEngine.Rendering.CullMode.Off
            }
        }
    }

    // ─────────────────────────────────────────
    public void RevertAllWalls()
    {
        // Re-enable backface culling (restore default)
        foreach (Material mat in fixedMaterials)
        {
            if (mat != null)
            {
                mat.SetInt("_Cull", 2); // Back-face culling ON (default)
            }
        }
        fixedMaterials.Clear();
        Debug.Log("[WallFixer] Reverted all walls to single-sided.");
    }

    // ─────────────────────────────────────────
    /// <summary>
    /// Fix a single material directly (call from other scripts if needed)
    /// </summary>
    public static Material MakeDoubleSided(Material original)
    {
        Material mat = new Material(original);
        mat.SetInt("_Cull", 0);
        return mat;
    }
}

// ─────────────────────────────────────────────────────────
// Custom Inspector Buttons
// ─────────────────────────────────────────────────────────
#if UNITY_EDITOR
[CustomEditor(typeof(DoubleSidedWallFixer))]
public class DoubleSidedWallFixerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DoubleSidedWallFixer fixer = (DoubleSidedWallFixer)target;

        EditorGUILayout.Space(10);

        GUI.backgroundColor = new Color(0.4f, 0.75f, 1f);
        if (GUILayout.Button("▶  Fix All Walls (Double-Sided)", GUILayout.Height(36)))
        {
            fixer.FixAllWalls();
        }

        EditorGUILayout.Space(4);

        GUI.backgroundColor = new Color(1f, 0.6f, 0.3f);
        if (GUILayout.Button("↩  Revert to Single-Sided", GUILayout.Height(28)))
        {
            fixer.RevertAllWalls();
        }

        GUI.backgroundColor = Color.white;

        EditorGUILayout.Space(8);
        EditorGUILayout.HelpBox(
            "Auto Find By Name: finds all objects with 'wall' in their name.\n" +
            "Auto Find By Tag: finds all objects tagged 'Wall'.\n" +
            "Or manually drag wall objects into the list above.",
            MessageType.Info
        );
    }
}
#endif
