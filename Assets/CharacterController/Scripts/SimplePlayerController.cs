using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimplePlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;
    public float gravity = -9.81f;
    public bool faceMovement = true;
    public float rotationSmoothTime = 0.12f; // Smoothing for rotation
    
    [Header("References")]
    public Transform cameraTransform;
    public VirtualStick virtualStick;
    public Transform orientation;
    
    [Header("Controls")]
    public bool forceTouchControls = false;
    
    private CharacterController _cc;
    private float _verticalVel;
    private Vector3 _moveDirection;
    private float _rotationVelocity;
    
    void Awake()
    {
        _cc = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        if (orientation == null) orientation = transform;
    }
    
    void OnEnable()
    {
        ToggleVirtualStick(UseTouch());
    }
    
    void Update()
    {
        ToggleVirtualStick(UseTouch());
        
        // Read input vector
        Vector2 input = UseTouch()
            ? (virtualStick ? virtualStick.Value : Vector2.zero)
            : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            
        if (input.sqrMagnitude > 1f) input.Normalize();
        
        // Player orientation-based movement
        Vector3 forward = orientation.forward;
        Vector3 right = orientation.right;
        
        // Flatten to XZ plane
        forward.y = 0f;
        forward.Normalize();
        right.y = 0f;
        right.Normalize();
        
        // Calculate movement vector based on player orientation
        Vector3 move = (right * input.x + forward * input.y) * moveSpeed;
        
        // Gravity & ground stick
        if (_cc.isGrounded && _verticalVel < 0f) _verticalVel = -2f;
        _verticalVel += gravity * Time.deltaTime;
        
        Vector3 velocity = move + Vector3.up * _verticalVel;
        _cc.Move(velocity * Time.deltaTime);
        
        // Only update movement direction if there's significant input
        if (input.sqrMagnitude > 0.1f)
        {
            _moveDirection = move.normalized;
        }
        
        // Face move direction with smoothing
        if (faceMovement && _moveDirection.sqrMagnitude > 0.01f)
        {
            float targetRotation = Mathf.Atan2(_moveDirection.x, _moveDirection.z) * Mathf.Rad2Deg;
            float rotation = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetRotation,
                ref _rotationVelocity,
                rotationSmoothTime
            );
            transform.rotation = Quaternion.Euler(0f, rotation, 0f);
        }
    }
    
    bool UseTouch()
    {
#if UNITY_EDITOR
        return forceTouchControls;
#else
        return forceTouchControls || Application.isMobilePlatform;
#endif
    }
    
    void ToggleVirtualStick(bool on)
    {
        if (virtualStick && virtualStick.gameObject.activeSelf != on)
            virtualStick.gameObject.SetActive(on);
    }
}