using UnityEngine;

/// <summary>
/// Global keyboard shortcuts to open or close all drawers and doors in the scene at once.
/// Attach to any persistent GameObject in the scene (e.g. Managers).
/// </summary>
public class OpenAllDrawers : MonoBehaviour
{
    [Header("Drawer Keys")]
    public KeyCode openAllDrawersKey = KeyCode.O;
    public KeyCode closeAllDrawersKey = KeyCode.L;

    [Header("Door Keys")]
    public KeyCode openAllDoorsKey = KeyCode.P;
    public KeyCode closeAllDoorsKey = KeyCode.I;

    [Header("Drawer Settings")]
    public float drawerOpenDistance = 0.35f;
    public float drawerOpenSpeed = 3f;

    private Drawer[] allDrawers;
    private Door[] allDoors;

    private const string LOG_PREFIX = "[OpenAllDrawers]";

    void Start()
    {
        // FindObjectsInactive.Include ensures drawers inside disabled cabinets are still found
        allDrawers = FindObjectsByType<Drawer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        allDoors = FindObjectsByType<Door>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Debug.Log($"{LOG_PREFIX} Found {allDrawers.Length} drawers, {allDoors.Length} doors.");
        Debug.Log($"{LOG_PREFIX} [{openAllDrawersKey}] open drawers | [{closeAllDrawersKey}] close drawers | [{openAllDoorsKey}] open doors | [{closeAllDoorsKey}] close doors");
    }

    void Update()
    {
        if (Input.GetKeyDown(openAllDrawersKey))
            SetAllDrawers(open: true);
        else if (Input.GetKeyDown(closeAllDrawersKey))
            SetAllDrawers(open: false);

        if (Input.GetKeyDown(openAllDoorsKey))
            SetAllDoors(open: true);
        else if (Input.GetKeyDown(closeAllDoorsKey))
            SetAllDoors(open: false);
    }

    /// <summary>
    /// Unlocks and opens or closes every drawer in the scene.
    /// </summary>
    public void SetAllDrawers(bool open)
    {
        foreach (Drawer drawer in allDrawers)
        {
            if (drawer == null) continue;

            // Ensure the drawer's GameObject is active so it can animate
            if (!drawer.gameObject.activeInHierarchy)
                drawer.gameObject.SetActive(true);

            DesktopDrawerController controller = drawer.GetComponent<DesktopDrawerController>();
            if (controller == null)
            {
                controller = drawer.gameObject.AddComponent<DesktopDrawerController>();
                controller.openDistance = drawerOpenDistance;
                controller.openSpeed = drawerOpenSpeed;
                // Awake ran Initialize() before openDistance was set — recalculate with correct value
                controller.Reinitialize();
            }

            // Unlock: bypasses VRTK state entirely — no dependency on [VRTK_Scripts]
            controller.isLocked = false;

            if (controller.isOpen != open)
                controller.ToggleDrawer();
        }

        Debug.Log($"{LOG_PREFIX} All drawers {(open ? "OPENED" : "CLOSED")}.");
    }

    /// <summary>
    /// Opens or closes every door in the scene via its Animator.
    /// </summary>
    public void SetAllDoors(bool open)
    {
        foreach (Door door in allDoors)
        {
            if (door == null) continue;
            door.SetDoorOpen(open);
        }

        Debug.Log($"{LOG_PREFIX} All doors {(open ? "OPENED" : "CLOSED")}.");
    }
}
