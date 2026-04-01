using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// DirectCullFixer
/// ----------------
/// This script directly sets _Cull = 0 on materials
/// by accessing the material property block directly.
/// Works even when _Cull is not listed in Saved Properties.
/// </summary>
public class DirectCullFixer : MonoBehaviour
{
    [Header("Target Objects")]
    [Tooltip("Leave empty to fix ALL renderers in scene")]
    public List<GameObject> specificObjects = new List<GameObject>();

    [Header("Skip These Name Keywords")]
    public List<string> skipKeywords = new List<string> { "floor", "ceiling", "roof", "ground", "sky" };

    // Store originals for revert
    private Dictionary<Renderer, Material[]> originalMaterials = new Dictionary<Renderer, Material[]>();

    // ─────────────────────────────────────────
    public void ApplyDoubleSided()
    {
        originalMaterials.Clear();

        Renderer[] allRenderers;

        if (specificObjects.Count > 0)
        {
            List<Renderer> list = new List<Renderer>();
            foreach (var obj in specificObjects)
            {
                if (obj != null)
                    list.AddRange(obj.GetComponentsInChildren<Renderer>());
            }
            allRenderers = list.ToArray();
        }
        else
        {
            allRenderers = FindObjectsOfType<Renderer>();
        }

        int fixedCount = 0;

#if UNITY_EDITOR
        // Cache already-created DS assets to avoid duplicates within this run.
        Dictionary<string, Material> savedAssetCache = new Dictionary<string, Material>();
#endif

        foreach (Renderer rend in allRenderers)
        {
            if (rend == null) continue;

            // Skip unwanted objects
            bool shouldSkip = false;
            string objName = rend.gameObject.name.ToLower();
            foreach (string keyword in skipKeywords)
            {
                if (objName.Contains(keyword.ToLower()))
                {
                    shouldSkip = true;
                    break;
                }
            }
            if (shouldSkip) continue;

            // Save originals
            originalMaterials[rend] = rend.sharedMaterials;

            Material[] original = rend.sharedMaterials;
            Material[] newMats = new Material[original.Length];

            for (int i = 0; i < original.Length; i++)
            {
                if (original[i] == null)
                {
                    newMats[i] = null;
                    continue;
                }

#if UNITY_EDITOR
                // Derive the save path next to the original material asset.
                string originalPath = AssetDatabase.GetAssetPath(original[i]);
                string baseName     = original[i].name.Replace("_DS", "");
                string dsName       = baseName + "_DS";
                string savePath;

                bool isSubAsset = !string.IsNullOrEmpty(originalPath) &&
                                  System.IO.Path.GetExtension(originalPath).ToLower() != ".mat";

                if (!string.IsNullOrEmpty(originalPath) && !isSubAsset)
                {
                    // Standalone .mat file — save DS variant beside it.
                    string dir = System.IO.Path.GetDirectoryName(originalPath).Replace('\\', '/');
                    savePath = $"{dir}/{dsName}.mat";
                }
                else
                {
                    // Sub-asset (embedded in .fbx etc.) or no path — save to Materials folder.
                    savePath = $"Assets/Materials/DoubleSided/{dsName}.mat";
                }

                // Reuse an already-saved asset if it exists on disk.
                if (savedAssetCache.TryGetValue(savePath, out Material cached))
                {
                    newMats[i] = cached;
                    continue;
                }

                Material existing = AssetDatabase.LoadAssetAtPath<Material>(savePath);
                if (existing != null)
                {
                    // Re-apply cull settings in case the file is stale.
                    ApplyCullOff(existing);
                    EditorUtility.SetDirty(existing);
                    savedAssetCache[savePath] = existing;
                    newMats[i] = existing;
                    fixedCount++;
                    continue;
                }

                // Create a brand-new material asset.
                Material mat = new Material(original[i]);
                mat.name = dsName;
                ApplyCullOff(mat);

                // Ensure the destination directory exists.
                string assetDir = System.IO.Path.GetDirectoryName(savePath).Replace('\\', '/');
                if (!AssetDatabase.IsValidFolder(assetDir))
                    System.IO.Directory.CreateDirectory(assetDir);

                AssetDatabase.CreateAsset(mat, savePath);
                savedAssetCache[savePath] = mat;
                newMats[i] = mat;
                fixedCount++;
#else
                // Runtime fallback (no asset saving available outside Editor).
                Material mat = new Material(original[i]);
                mat.name = original[i].name.Replace("_DS", "") + "_DS";
                ApplyCullOff(mat);
                newMats[i] = mat;
                fixedCount++;
#endif
            }

            rend.sharedMaterials = newMats;

#if UNITY_EDITOR
            EditorUtility.SetDirty(rend);
#endif
        }

#if UNITY_EDITOR
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
#endif

        Debug.Log($"[DirectCullFixer] Applied double-sided to {fixedCount} materials across {allRenderers.Length} renderers.");

#if UNITY_EDITOR
        EditorUtility.DisplayDialog("Done!",
            $"Saved {fixedCount} double-sided material asset(s).\n\nWalls will now be solid from outside even after reloading the project.",
            "OK");
#endif
    }

    /// <summary>Applies all known cull-off properties to a material.</summary>
    private static void ApplyCullOff(Material mat)
    {
        mat.SetInt("_Cull", 0);
        mat.SetFloat("_Cull", 0f);
        mat.SetOverrideTag("RenderType", "Opaque");
        mat.EnableKeyword("_DOUBLESIDED_ON");
        mat.EnableKeyword("_CULL_OFF");

        if (mat.HasProperty("_CullMode"))
            mat.SetFloat("_CullMode", 0f);
        if (mat.HasProperty("_CullModeForward"))
            mat.SetFloat("_CullModeForward", 0f);
        if (mat.HasProperty("_TwoSided"))
            mat.SetFloat("_TwoSided", 1f);
    }

    // ─────────────────────────────────────────
    public void RevertAll()
    {
        foreach (var kvp in originalMaterials)
        {
            if (kvp.Key != null)
                kvp.Key.sharedMaterials = kvp.Value;
        }
        originalMaterials.Clear();
        Debug.Log("[DirectCullFixer] Reverted all materials.");
    }
}

// ─────────────────────────────────────────────────────────
#if UNITY_EDITOR
[CustomEditor(typeof(DirectCullFixer))]
public class DirectCullFixerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DirectCullFixer fixer = (DirectCullFixer)target;

        EditorGUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "Leave 'Specific Objects' list EMPTY to fix everything in the scene automatically.",
            MessageType.Info);

        EditorGUILayout.Space(6);

        GUI.backgroundColor = new Color(0.2f, 0.85f, 0.3f);
        if (GUILayout.Button("▶  Apply Double-Sided Fix", GUILayout.Height(40)))
        {
            fixer.ApplyDoubleSided();
        }

        EditorGUILayout.Space(4);

        GUI.backgroundColor = new Color(1f, 0.45f, 0.3f);
        if (GUILayout.Button("↩  Revert All", GUILayout.Height(28)))
        {
            fixer.RevertAll();
        }

        GUI.backgroundColor = Color.white;
    }
}
#endif
