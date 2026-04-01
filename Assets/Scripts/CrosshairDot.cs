using UnityEngine;

/// <summary>Draws a filled circle at the centre of the screen every frame.</summary>
public class CrosshairDot : MonoBehaviour
{
    [Header("Dot Settings")]
    public int radius = 6;
    public Color dotColor = new Color(0f, 0f, 0f, 0.85f);

    private Texture2D _dotTexture;
    private int _builtRadius;
    private Color _builtColor;

    void Awake()
    {
        BuildTexture();
    }

    /// <summary>Rebuilds the texture immediately when values are changed in the Inspector.</summary>
    void OnValidate()
    {
        radius = Mathf.Max(1, radius);
        BuildTexture();
    }

    void OnGUI()
    {
        // Rebuild if settings drifted at runtime.
        if (_dotTexture == null || _builtRadius != radius || _builtColor != dotColor)
            BuildTexture();

        int diameter = radius * 2;
        float x = (Screen.width  - diameter) * 0.5f;
        float y = (Screen.height - diameter) * 0.5f;

        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(x, y, diameter, diameter), _dotTexture);
    }

    // Creates a circular texture at runtime — no sprite asset needed.
    void BuildTexture()
    {
        if (radius < 1) return;

        int diameter = radius * 2;
        _dotTexture = new Texture2D(diameter, diameter, TextureFormat.RGBA32, false);
        _dotTexture.filterMode = FilterMode.Bilinear;

        Color clear  = Color.clear;
        float centre = radius - 0.5f;

        for (int py = 0; py < diameter; py++)
        {
            for (int px = 0; px < diameter; px++)
            {
                float dist = Vector2.Distance(new Vector2(px, py), new Vector2(centre, centre));
                // Smooth anti-aliased edge
                float alpha = Mathf.Clamp01(radius - dist);
                Color pixel = dotColor;
                pixel.a *= alpha;
                _dotTexture.SetPixel(px, py, dist <= radius ? pixel : clear);
            }
        }

        _dotTexture.Apply();

        _builtRadius = radius;
        _builtColor  = dotColor;
    }
}
