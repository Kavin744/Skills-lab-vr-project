using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using VRTK;

public class Drawer : MonoBehaviour {

    //public string medicineInDrawer;
    public List<string> medicinesInDrawer;
    public GameObject drawerLight;

    [SerializeField] private float openDistance = 0.3f;
    [SerializeField] private float openSpeed = 1.5f;

    private VRTK_InteractableObject interactScript;
    private Rigidbody rb;
    private Vector3 closedWorldPosition;
    private bool isOpen = false;
    private Coroutine slideCoroutine;

    void Start()
    {
        interactScript = GetComponent<VRTK_InteractableObject>();
        rb = GetComponent<Rigidbody>();

        // Lock physics FIRST so the ConfigurableJoint cannot drift the drawer
        // before we snapshot the closed position.
        SetRigidbodyStatus(false);

        // Snap to parent's local origin to eliminate any joint-induced drift.
        transform.localPosition = Vector3.zero;
        closedWorldPosition = transform.position;

        SetGrabStatus(false);

        // Guard: [VRTK_Scripts] may be disabled, leaving interactScript uninitialized
        if (interactScript != null)
            interactScript.InteractableObjectGrabbed += new InteractableObjectEventHandler(ObjectGrabbed);
    }

    public bool IsGrabbable
    {
        get { return interactScript != null && interactScript.isGrabbable; }
    }

    public bool IsOpen => isOpen;

    /// <summary>Opens the drawer by sliding it outward in world space using the root object's forward direction.</summary>
    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        SetGrabStatus(true);
        Vector3 openWorldPosition = closedWorldPosition + transform.root.forward * openDistance;
        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlideTo(openWorldPosition, true));
    }

    /// <summary>Closes the drawer by sliding it back to the closed world position.</summary>
    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlideTo(closedWorldPosition, false));
    }

    /// <summary>Toggles between open and closed states.</summary>
    public void Toggle()
    {
        if (isOpen) Close();
        else Open();
    }

    private IEnumerator SlideTo(Vector3 targetWorldPos, bool openingDrawer)
    {
        // Keep kinematic throughout — joint cannot fight transform.position when kinematic
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        while (Vector3.Distance(transform.position, targetWorldPos) > 0.001f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, targetWorldPos, openSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetWorldPos;

        // Stay kinematic so the ConfigurableJoint cannot snap the drawer back
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        if (!openingDrawer) SetGrabStatus(false);
    }

    // Enable/disable drawer light
    public void SetLightStatus(bool enableLight)
    {
        if (drawerLight == null) return;
        drawerLight.SetActive(enableLight);
    }

    // Make drawer grabbable/ungrabbable (lock)
    public void SetGrabStatus(bool enableGrab)
    {
        if (interactScript == null) return;
        interactScript.isGrabbable = enableGrab;
    }

    // Drawer will be locked (freeze pos & rot)
    public void SetRigidbodyStatus(bool unlockZ)
    {
        if (unlockZ) // Unfreeze pos z to unlock drawer
        {  
            rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY;
            rb.isKinematic = false;
        }
        else
        { 
            rb.constraints = RigidbodyConstraints.FreezeAll;
            rb.isKinematic = true;
        }
    }

    // Called when object(drawer) is grabbed
    private void ObjectGrabbed(object sender, InteractableObjectEventArgs e)
    {
        //SetLightStatus(false); --> turn off when start pos reached
    }

}
