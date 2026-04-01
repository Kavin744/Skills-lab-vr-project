using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ItemXRI : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    public bool touchesTable;
    public bool isGrabbed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();
        
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(ObjectGrabbed);
            grabInteractable.selectExited.AddListener(ObjectReleased);
        }
    }

    void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(ObjectGrabbed);
            grabInteractable.selectExited.RemoveListener(ObjectReleased);
        }
    }

    private void ObjectGrabbed(SelectEnterEventArgs args)
    {
        rb.constraints = RigidbodyConstraints.None;
        transform.parent = null;
        isGrabbed = true;
    }

    private void ObjectReleased(SelectExitEventArgs args)
    {
        isGrabbed = false;
    }
}
