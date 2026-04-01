using UnityEngine;

/// <summary>
/// Slides the EntranceDoor_Glass open/closed when the player presses the interact key.
/// Attach to the EntranceDoor_Glass GameObject.
/// </summary>
public class EntranceDoorController : MonoBehaviour
{
    [Header("Input")]
    public KeyCode interactKey = KeyCode.F;

    [Header("Slide Settings")]
    public Vector3 slideOffset = new Vector3(0f, 0f, 2f);
    public float slideSpeed = 3f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private Vector3 targetPosition;
    private bool isOpen = false;

    private const float SnapThreshold = 0.005f;
    private const string LOG_PREFIX = "[EntranceDoorController]";

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + slideOffset;
        targetPosition = closedPosition;

        Debug.Log($"{LOG_PREFIX} Press [{interactKey}] to open/close the entrance door.");
    }

    void Update()
    {
        if (Input.GetKeyDown(interactKey))
            Toggle();

        AnimateDoor();
    }

    /// <summary>
    /// Toggles the door between open and closed states.
    /// </summary>
    public void Toggle()
    {
        isOpen = !isOpen;
        targetPosition = isOpen ? openPosition : closedPosition;
        Debug.Log($"{LOG_PREFIX} Door {(isOpen ? "OPENING" : "CLOSING")}.");
    }

    private void AnimateDoor()
    {
        if (Vector3.Distance(transform.position, targetPosition) < SnapThreshold)
        {
            transform.position = targetPosition;
            return;
        }

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * slideSpeed);
    }
}
