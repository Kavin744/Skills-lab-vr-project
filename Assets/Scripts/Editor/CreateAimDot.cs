using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class CreateAimDot
{
    [MenuItem("Tools/Create Aim Dot")]
    public static void Create()
    {
        // Canvas
        var canvasGO = new GameObject("AimDotCanvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var raycaster = canvasGO.AddComponent<GraphicRaycaster>();
        raycaster.ignoreReversedGraphics = true;
        raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;

        // Dot
        var dotGO = new GameObject("AimDot");
        dotGO.transform.SetParent(canvasGO.transform, false);

        var rect = dotGO.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(12f, 12f);

        var img = dotGO.AddComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0.85f);
        img.raycastTarget = false;

        Undo.RegisterCreatedObjectUndo(canvasGO, "Create Aim Dot");
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Selection.activeGameObject = dotGO;
        Debug.Log("[CreateAimDot] AimDotCanvas/AimDot created successfully.");
    }
}
