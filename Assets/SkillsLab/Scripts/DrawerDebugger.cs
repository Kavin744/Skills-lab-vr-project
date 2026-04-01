using UnityEngine;

public class DrawerDebugger : MonoBehaviour
{
    public float debugRayDistance = 10f;
    public LayerMask debugLayers = -1;
    public KeyCode debugKey = KeyCode.G;
    
    private Camera playerCamera;
    
    void Start()
    {
        playerCamera = Camera.main;
        Debug.Log("=== DRAWER DEBUGGER STARTED ===");
        Debug.Log("Press G to see what you're looking at");
        Debug.Log("Press F to try opening drawer");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(debugKey))
        {
            DebugRaycast();
        }
        
        if (Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("=== F KEY PRESSED ===");
            TestDrawerInteraction();
        }
    }
    
    void DebugRaycast()
    {
        Debug.Log("=== DEBUG RAYCAST (G key) ===");
        
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        Debug.Log("Ray origin: " + ray.origin + " | Direction: " + ray.direction);
        
        RaycastHit[] hits = Physics.RaycastAll(ray, debugRayDistance, debugLayers);
        Debug.Log("Found " + hits.Length + " objects in raycast");
        
        foreach (RaycastHit hit in hits)
        {
            Debug.Log("  - Hit: " + hit.collider.gameObject.name + " at distance: " + hit.distance);
            Debug.Log("    Has Drawer component: " + (hit.collider.GetComponent<Drawer>() != null));
            Debug.Log("    Has Drawer in parent: " + (hit.collider.GetComponentInParent<Drawer>() != null));
            
            if (hit.collider.GetComponentInParent<Drawer>() != null)
            {
                Drawer d = hit.collider.GetComponentInParent<Drawer>();
                Debug.Log("    Drawer found on: " + d.gameObject.name);
                
                try
                {
                    bool isGrabbable = d.IsGrabbable;
                    Debug.Log("    IsGrabbable: " + isGrabbable);
                }
                catch (System.Exception e)
                {
                    Debug.LogError("    Error checking IsGrabbable: " + e.Message);
                    Debug.LogError("    This means the drawer has missing VRTK components!");
                }
            }
        }
    }
    
    void TestDrawerInteraction()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit[] hits = Physics.RaycastAll(ray, 5f, -1);
        
        Debug.Log("Testing drawer interaction...");
        Debug.Log("Found " + hits.Length + " objects");
        
        bool foundDrawer = false;
        
        foreach (RaycastHit hit in hits)
        {
            Drawer drawer = hit.collider.GetComponentInParent<Drawer>();
            if (drawer != null)
            {
                foundDrawer = true;
                Debug.Log("FOUND DRAWER: " + drawer.gameObject.name);
                
                SimpleDrawerTest simpleTest = drawer.GetComponent<SimpleDrawerTest>();
                if (simpleTest != null)
                {
                    Debug.Log("Has SimpleDrawerTest - toggling!");
                    simpleTest.ToggleDrawer();
                }
                else
                {
                    Debug.Log("NO SimpleDrawerTest component - adding it now!");
                    simpleTest = drawer.gameObject.AddComponent<SimpleDrawerTest>();
                    simpleTest.ToggleDrawer();
                }
                
                break;
            }
        }
        
        if (!foundDrawer)
        {
            Debug.LogWarning("NO DRAWER FOUND in raycast. Press G to debug what you're looking at.");
        }
    }
}
