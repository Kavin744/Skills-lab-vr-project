using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// SceneWideDoubleSidedFixer
/// --------------------------
/// This version fixes ALL renderers in the scene, or lets you
/// pick specific objects by clicking them in the Scene view.
///
/// HOW TO USE:
/// 1. Attach to any empty GameObject
/// 2. Choose a Fix Mode in the Inspector
/// 3. Click the Fix button
/// </summary>
public class SceneWideDoubleSidedFixer : MonoBehaviour
{
    public enum FixMode
    {
        FixSelectedObjects,     // Only fix objects dragged into the list
        FixEverythingInScene,   // Fix ALL renderers in the entire scene
        FixByPartialName,       // Fix objects whose name contains the keyword
    }

    [Header("Mode")]
    public FixMode fixMode = FixMode.FixSelectedObjects;

    [Header("Fix Selected Objects Mode")]
    [Tooltip("Drag any GameObjects here to fix them")]
    public List<GameObject> targetObjects = new List<GameObject>();

    [Header("Fix By Name Mode")]
    [Tooltip("Any object whose name CONTAINS this keyword will be fixed")]
    public string nameKeyword = "wall";

    [Header("Options")]
    public bool includeChildren = true;
    public bool skipFloorAndCeiling = true;

    [HideInInspector]
    public List<FixedMaterialEntry> fixedEntries = new List<FixedMaterialEntry>();

    [System.Serializable]
    public class FixedMaterialEntry
    {
        public Renderer renderer;
        public Material[] originalMaterials;
    }

    // ─────────────────────────────────────────
    public void FixWalls()
    {
        fixedEntries.Clear();
        int fixedCount = 0;

        List<Renderer> renderers = new List<Renderer>();

        switch (fixMode)
        {
            case FixMode.FixSelectedObjects:
                foreach (var obj in targetObjects)
                {
                    if (obj == null) continue;
                    if (includeChildren)
                        renderers.AddRange(obj.GetComponentsInChildren<Renderer>());
                    else
                    {
                        var r = obj.GetComponent<Renderer>();
                        if (r) renderers.Add(r);
                    }
                }
                break;

            case FixMode.FixEverythingInScene:
                renderers.AddRange(FindObjectsOfType<Renderer>());
                break;

            case FixMode.FixByPartialName:
                foreach (Renderer r in FindObjectsOfType<Renderer>())
                {
                    if (r.gameObject.name.ToLower().Contains(nameKeyword.ToLower()))
                        renderers.Add(r);
                }
                break;
        }

        if (renderers.Count == 0)
        {
            Debug.LogWarning("[SceneWideDoubleSidedFixer] No renderers found with the selected mode.");
#if UNITY_EDITOR
            EditorUtility.DisplayDialog("Nothing Found",
                "No renderers were found.\n\nTry switching Fix Mode to 'Fix Everything In Scene' or drag objects manually.",
                "OK");
#endif
            return;
        }

        foreach (Renderer r in renderers)
        {
            if (r == null) continue;

            // Optionally skip floor and ceiling
            if (skipFloorAndCeiling)
            {
                string n = r.gameObject.name.ToLower();
                if (n.Contains("floor") || n.Contains("ceiling") || n.Contains("roof") || n.Contains("ground"))
                    continue;
            }

            // Save original materials for revert
            FixedMaterialEntry entry = new FixedMaterialEntry
            {
                renderer = r,
                originalMaterials = r.sharedMaterials
            };
            fixedEntries.Add(entry);

            // Apply double-sided to each material
            Material[] mats = r.sharedMaterials;
            Material[] newMats = new Material[mats.Length];

            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] == null)
                {
                    newMats[i] = null;
                    continue;
                }

                Material m = new Material(mats[i]);
                m.name = mats[i].name + "_DS";

                // ── Core fix: disable backface culling ──
                m.SetInt("_Cull", 0);

                // URP support
                if (m.HasProperty("_CullMode"))
                    m.SetFloat("_CullMode", 0);

                // HDRP support
                if (m.HasProperty("_CullModeForward"))
                    m.SetFloat("_CullModeForward", 0);

                // Try enabling double-sided keyword
                m.EnableKeyword("_DOUBLESIDED_ON");

                newMats[i] = m;
                fixedCount++;
            }

            r.sharedMaterials = newMats;
        }

        Debug.Log($"[SceneWideDoubleSidedFixer] ✅ Fixed {fixedCount} materials on {renderers.Count} renderers.");

#if UNITY_EDITOR
        EditorUtility.DisplayDialog("Fix Complete ✅",
            $"Fixed {fixedCount} materials on {renderers.Count} objects.\n\nWalls should now be visible from both sides!",
            "OK");
#endif
    }

    // ─────────────────────────────────────────
    public void RevertAll()
    {
        int count = 0;
        foreach (var entry in fixedEntries)
        {
            if (entry.renderer != null && entry.originalMaterials != null)
            {
                entry.renderer.sharedMaterials = entry.originalMaterials;
                count++;
            }
        }
        fixedEntries.Clear();
        Debug.Log($"[SceneWideDoubleSidedFixer] Reverted {count} objects to original materials.");
    }
}

// ─────────────────────────────────────────────────────────
#if UNITY_EDITOR
[CustomEditor(typeof(SceneWideDoubleSidedFixer))]
public class SceneWideDoubleSidedFixerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        SceneWideDoubleSidedFixer fixer = (SceneWideDoubleSidedFixer)target;

        EditorGUILayout.Space(10);

        // Mode hint box
        switch (fixer.fixMode)
        {
            case SceneWideDoubleSidedFixer.FixMode.FixSelectedObjects:
                EditorGUILayout.HelpBox(
                    "MODE: Drag your transparent wall GameObjects into the 'Target Objects' list above, then click Fix.",
                    MessageType.Info);
                break;
            case SceneWideDoubleSidedFixer.FixMode.FixEverythingInScene:
                EditorGUILayout.HelpBox(
                    "MODE: Will fix ALL renderers in the scene. Use this if you're unsure of wall names.",
                    MessageType.Warning);
                break;
            case SceneWideDoubleSidedFixer.FixMode.FixByPartialName:
                EditorGUILayout.HelpBox(
                    $"MODE: Will fix all objects whose name contains '{fixer.nameKeyword}'. Change the keyword to match your wall names.",
                    MessageType.Info);
                break;
        }

        EditorGUILayout.Space(6);

        GUI.backgroundColor = new Color(0.3f, 0.85f, 0.4f);
        if (GUILayout.Button("▶  Fix Walls Now", GUILayout.Height(38)))
        {
            fixer.FixWalls();
        }

        EditorGUILayout.Space(4);

        GUI.backgroundColor = new Color(1f, 0.55f, 0.3f);
        if (GUILayout.Button("↩  Revert All to Original", GUILayout.Height(28)))
        {
            fixer.RevertAll();
        }

        GUI.backgroundColor = Color.white;
    }
}
#endif
