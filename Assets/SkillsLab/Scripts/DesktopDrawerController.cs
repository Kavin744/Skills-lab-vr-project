using UnityEngine;

public class DesktopDrawerController : MonoBehaviour
{
    [Header("Drawer Settings")]
    public float openDistance = 0.5f;
    public float openSpeed = 3f;
    
    [Header("Status")]
    public bool isOpen = false;
    public bool isLocked = true;
    
    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isAnimating = false;
    private bool isInitialized = false;
    private Drawer drawerScript;
    private Rigidbody rb;

    void Awake()
    {
        Initialize();
    }

    /// <summary>
    /// Captures closed/open world-space positions and caches components.
    /// Uses transform.root.forward as the open direction so parent rotations and
    /// non-uniform scales (e.g. Col1/Col2/Col3 at 270° X, scale 100) are bypassed.
    /// Safe to call right after AddComponent at runtime.
    /// </summary>
    public void Initialize()
    {
        if (isInitialized) return;
        drawerScript = GetComponent<Drawer>();
        rb = GetComponent<Rigidbody>();

        // World-space positions — immune to parent rotation/scale distortion
        closedPosition = transform.position;

        // Cabinet forward = the direction drawers open toward the player.
        // Both GrayVanas and BlueVanas are rotated 180° Y, so root.forward = world (0,0,-1).
        Vector3 openDir = transform.root.forward;
        openPosition = closedPosition + openDir * openDistance;

        isInitialized = true;
    }

    /// <summary>
    /// Recalculates open position using the current openDistance.
    /// Call after changing openDistance at runtime.
    /// </summary>
    public void Reinitialize()
    {
        isInitialized = false;
        Initialize();
    }

    void Update()
    {
        if (isAnimating)
            AnimateDrawer();
    }

    /// <summary>
    /// Toggles the drawer open or closed. Set isLocked = false before calling to allow movement.
    /// Forces the Rigidbody kinematic so localPosition Lerp is not overridden by physics.
    /// </summary>
    public void ToggleDrawer()
    {
        if (isLocked)
        {
            Debug.Log($"[DesktopDrawerController] Drawer '{name}' is locked.");
            return;
        }

        // Force kinematic so direct localPosition manipulation is not fought by physics or the ConfigurableJoint
        if (rb != null) rb.isKinematic = true;

        isOpen = !isOpen;
        isAnimating = true;
    }
    
    void AnimateDrawer()
    {
        Vector3 targetPosition = isOpen ? openPosition : closedPosition;
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Time.deltaTime * openSpeed
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.001f)
        {
            transform.position = targetPosition;
            isAnimating = false;
        }
    }
    
    void OnMouseDown()
    {
        ToggleDrawer();
    }
}
