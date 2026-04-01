using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour {

    private Animator anim;
	protected string state;

    private void Start()
    {
		//state = "opened";
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.name == "Head")
        {
            anim.SetBool("open", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Head")
        {
            anim.SetBool("open", false);
        }
    }

    public void ResetBoolean(string doorState)
    {
		/*state = doorState;
        if(doorState == "opened")
        {
            anim.SetBool("open", false);
            Debug.Log("open bool reset");
        }
        else if(doorState == "closed")
        {
            anim.SetBool("close", false);
            Debug.Log("close bool reset");
        }   */
    }

    /// <summary>
    /// Toggles the door open or closed via its Animator "open" bool.
    /// </summary>
    public void ToggleDoor()
    {
        if (anim == null) return;
        anim.SetBool("open", !anim.GetBool("open"));
    }

    /// <summary>
    /// Explicitly sets the door open or closed via its Animator.
    /// </summary>
    public void SetDoorOpen(bool open)
    {
        if (anim == null) return;
        anim.SetBool("open", open);
    }
}
