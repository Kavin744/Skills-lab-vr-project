using UnityEngine;

public class SimpleDrawerTest : MonoBehaviour
{
    [Header("Test Drawer Settings")]
    public float openDistance = 0.5f;
    public float openSpeed = 3f;
    public KeyCode testKey = KeyCode.T;
    
    [Header("Status")]
    public bool isOpen = false;
    
    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isAnimating = false;
    
    void Start()
    {
        closedPosition = transform.localPosition;
        openPosition = closedPosition + new Vector3(0, 0, openDistance);
        
        Debug.Log("SimpleDrawerTest added to: " + gameObject.name + " at position: " + transform.position);
    }
    
    void Update()
    {
        if (Input.GetKeyDown(testKey))
        {
            Debug.Log("T key pressed - Testing drawer: " + gameObject.name);
            ToggleDrawer();
        }
        
        if (isAnimating)
        {
            AnimateDrawer();
        }
    }
    
    public void ToggleDrawer()
    {
        isOpen = !isOpen;
        isAnimating = true;
        Debug.Log("Drawer " + gameObject.name + " toggled. IsOpen: " + isOpen);
    }
    
    void AnimateDrawer()
    {
        Vector3 targetPosition = isOpen ? openPosition : closedPosition;
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            Time.deltaTime * openSpeed
        );
        
        if (Vector3.Distance(transform.localPosition, targetPosition) < 0.01f)
        {
            transform.localPosition = targetPosition;
            isAnimating = false;
            Debug.Log("Drawer " + gameObject.name + " animation complete");
        }
    }
    
    void OnMouseDown()
    {
        Debug.Log("Drawer clicked: " + gameObject.name);
        ToggleDrawer();
    }
}
