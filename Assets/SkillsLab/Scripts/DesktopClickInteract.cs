using UnityEngine;

public class DesktopClickInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float drawerInteractionRange = 5f;
    public float doorInteractionRange = 3f;
    public LayerMask interactionLayers = -1;
    
    [Header("Feedback")]
    public bool showDebugMessages = true;
    
    private Camera playerCamera;
    private Drawer currentDrawer;
    
    void Start()
    {
        playerCamera = Camera.main;
    }
    
    void Update()
    {
        CheckForDrawerInView();
        
        if (Input.GetKeyDown(KeyCode.F))
        {
            TryInteract();
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            Managers.DrawersMan.OpenAll();
            if (showDebugMessages)
                Debug.Log("[O] All drawers OPENED");
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            Managers.DrawersMan.CloseAll();
            if (showDebugMessages)
                Debug.Log("[L] All drawers CLOSED");
        }
    }
    
    void CheckForDrawerInView()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, drawerInteractionRange, interactionLayers))
        {
            Drawer drawer = hit.collider.GetComponentInParent<Drawer>();
            if (drawer != null && drawer != currentDrawer)
            {
                currentDrawer = drawer;
                if (showDebugMessages)
                    Debug.Log("[F] to open/close drawer: " + drawer.gameObject.name);
            }
        }
        else
        {
            currentDrawer = null;
        }
    }
    
    void TryInteract()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit[] hits = Physics.RaycastAll(ray, drawerInteractionRange, interactionLayers);

        foreach (RaycastHit hit in hits)
        {
            Drawer drawer = hit.collider.GetComponentInParent<Drawer>();
            if (drawer != null)
            {
                drawer.Toggle();

                if (showDebugMessages)
                    Debug.Log("Drawer " + (drawer.IsOpen ? "OPENED" : "CLOSED") + ": " + drawer.gameObject.name);

                return;
            }
        }

        RaycastHit doorHit;
        if (Physics.Raycast(ray, out doorHit, doorInteractionRange, interactionLayers))
        {
            Door door = doorHit.collider.GetComponentInParent<Door>();
            if (door != null)
            {
                door.ToggleDoor();
                if (showDebugMessages)
                    Debug.Log("[F] Door toggled: " + door.gameObject.name);
                return;
            }
        }

        if (showDebugMessages)
            Debug.Log("No drawer or door in range. Look directly at one and press F.");
    }
}
