using UnityEngine;

public enum Hand { Left, Right }

public class HandController : MonoBehaviour
{
    [Header("Hand Settings")]
    public Transform leftHand;
    public Transform rightHand;
    public Transform grabPoint;
    
    [Header("Animation Settings")]
    public float bobSpeed = 0.15f;
    public float bobAmount = 0.02f;
    public float swayAmount = 0.05f;
    
    private Vector3 leftHandStartPos;
    private Vector3 rightHandStartPos;
    private float walkTimer = 0f;
    private CharacterController characterController;
    
    void Start()
    {
        if (leftHand != null)
            leftHandStartPos = leftHand.localPosition;
            
        if (rightHand != null)
            rightHandStartPos = rightHand.localPosition;
            
        characterController = GetComponentInParent<CharacterController>();
    }
    
    void Update()
    {
        HandleHandBob();
        HandleHandSway();
    }
    
    void HandleHandBob()
    {
        if (characterController == null || !characterController.isGrounded)
            return;
            
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
        {
            walkTimer += Time.deltaTime * bobSpeed * 10f;
            
            float bobY = Mathf.Sin(walkTimer) * bobAmount;
            float bobX = Mathf.Cos(walkTimer * 0.5f) * bobAmount * 0.5f;
            
            if (leftHand != null)
                leftHand.localPosition = leftHandStartPos + new Vector3(-bobX, bobY, 0);
            
            if (rightHand != null)
                rightHand.localPosition = rightHandStartPos + new Vector3(bobX, bobY, 0);
        }
        else
        {
            walkTimer = 0f;
            
            if (leftHand != null)
                leftHand.localPosition = Vector3.Lerp(leftHand.localPosition, leftHandStartPos, Time.deltaTime * 5f);
                
            if (rightHand != null)
                rightHand.localPosition = Vector3.Lerp(rightHand.localPosition, rightHandStartPos, Time.deltaTime * 5f);
        }
    }
    
    void HandleHandSway()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        
        if (leftHand != null)
        {
            Quaternion swayRotation = Quaternion.Euler(-mouseY * swayAmount, -mouseX * swayAmount, mouseX * swayAmount * 2f);
            leftHand.localRotation = Quaternion.Slerp(leftHand.localRotation, swayRotation, Time.deltaTime * 5f);
        }
        
        if (rightHand != null)
        {
            Quaternion swayRotation = Quaternion.Euler(-mouseY * swayAmount, -mouseX * swayAmount, -mouseX * swayAmount * 2f);
            rightHand.localRotation = Quaternion.Slerp(rightHand.localRotation, swayRotation, Time.deltaTime * 5f);
        }
    }

    /// <summary>Animates the grab pose for the specified hand.</summary>
    public void AnimateGrab(bool grabbing, Hand hand)
    {
        float targetScale = grabbing ? 0.9f : 1f;

        if (hand == Hand.Right && rightHand != null)
            rightHand.localScale = Vector3.Lerp(rightHand.localScale, Vector3.one * targetScale, Time.deltaTime * 10f);
        else if (hand == Hand.Left && leftHand != null)
            leftHand.localScale = Vector3.Lerp(leftHand.localScale, Vector3.one * targetScale, Time.deltaTime * 10f);
    }
}
