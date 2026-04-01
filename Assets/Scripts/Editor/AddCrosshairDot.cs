using UnityEditor;
using UnityEngine;

public static class AddCrosshairDot
{
    [MenuItem("Tools/Add Crosshair Dot to Scene")]
    public static void Add()
    {
        // Remove any existing one first to avoid duplicates
        var existing = Object.FindFirstObjectByType<CrosshairDot>();
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing.gameObject);
            Debug.Log("[AddCrosshairDot] Removed existing CrosshairDot.");
        }

        var go = new GameObject("CrosshairDot");
        var dot = go.AddComponent<CrosshairDot>();
        dot.radius   = 5;
        dot.dotColor = Color.white;

        Undo.RegisterCreatedObjectUndo(go, "Add Crosshair Dot");
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Selection.activeGameObject = go;
        Debug.Log("[AddCrosshairDot] CrosshairDot added to scene.");
    }
}
