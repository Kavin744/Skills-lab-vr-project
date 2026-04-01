using UnityEngine;

/// <summary>
/// Slides the door open when the player enters openDistance, closes when they leave.
/// Attach to the Door GameObject. Set slideOffset to match the door's local slide axis.
/// </summary>
public class AutoDoorOpener : MonoBehaviour
{
    [Header("Proximity Settings")]
    public float openDistance = 2f;
    public string playerObjectName = "DesktopPlayer";

    [Header("Slide Settings")]
    public float openSpeed = 2f;
    public Vector3 slideOffset = new Vector3(1.5f, 0f, 0f);

    private Transform playerTransform;
    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen = false;
    private bool isAnimating = false;

    private const float SnapThreshold = 0.005f;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + slideOffset;

        GameObject player = GameObject.Find(playerObjectName);
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning($"[AutoDoorOpener] Could not find player GameObject named '{playerObjectName}' on {gameObject.name}.");
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance < openDistance && !isOpen)
        {
            isOpen = true;
            isAnimating = true;
        }
        else if (distance >= openDistance && isOpen)
        {
            isOpen = false;
            isAnimating = true;
        }

        if (isAnimating)
        {
            AnimateDoor();
        }
    }

    /// <summary>
    /// Smoothly slides the door towards the target position.
    /// </summary>
    private void AnimateDoor()
    {
        Vector3 targetPosition = isOpen ? openPosition : closedPosition;
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * openSpeed);

        if (Vector3.Distance(transform.position, targetPosition) < SnapThreshold)
        {
            transform.position = targetPosition;
            isAnimating = false;
        }
    }
}
