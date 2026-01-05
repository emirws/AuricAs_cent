using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float sprintMultiplier = 1.5f;
    public float jumpForce = 7f;

    [Header("Crouch Settings")]
    public float crouchHeight = 1f;
    private float originalHeight;
    private Vector3 originalCenter;
    private Vector3 crouchCenter;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.3f;
    public LayerMask groundLayer;
    
    [HideInInspector] public bool canMove = true;

    // Components
    private Rigidbody _rb;
    private Animator animator;
    private CapsuleCollider col;

    // State Variables
    private bool isGrounded;
    private bool isCrouching = false;
    private bool canDoubleJump = false;

    // Animator Hashes (Performance)
    private readonly int speedHash = Animator.StringToHash("Speed");
    private readonly int groundedHash = Animator.StringToHash("isGrounded");
    private readonly int fallingHash = Animator.StringToHash("isFalling");
    private readonly int crouchHash = Animator.StringToHash("isCrouching");
    private readonly int sprintHash = Animator.StringToHash("kosuyorMu");
    private readonly int jumpTriggerHash = Animator.StringToHash("Jumping");

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        col = GetComponent<CapsuleCollider>();
    }

    void Start()
    {
        _rb.freezeRotation = true;

        if (col != null)
        {
            originalHeight = col.height;
            originalCenter = col.center;
            crouchCenter = new Vector3(originalCenter.x, crouchHeight / 2f, originalCenter.z);
        }
    }

    void Update()
    {
        if (!canMove) return;

        CheckGroundStatus();
        HandleInput();
        UpdateAnimationStates();
    }

    void FixedUpdate()
    {
        if (canMove) MovePlayer();
    }

    private void CheckGroundStatus()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundRadius, groundLayer);
    }

    private void HandleInput()
    {
        // Jump Logic
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                ExecuteJump();
                canDoubleJump = true;
            }
            else if (canDoubleJump)
            {
                ExecuteJump();
                canDoubleJump = false;
            }
        }

        // Crouch Logic
        if (Input.GetKeyDown(KeyCode.C)) ToggleCrouch(true);
        if (Input.GetKeyUp(KeyCode.C)) ToggleCrouch(false);

        // Interaction
        if (Input.GetKeyDown(KeyCode.E)) CheckForInteractables();
    }

    private void MovePlayer()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(h, 0, v).normalized;

        if (inputDir.magnitude >= 0.1f)
        {
            Vector3 moveDir = (transform.forward * v) + (transform.right * h);
            bool isSprinting = Input.GetKey(KeyCode.LeftShift);
            
            float speed = (isSprinting && !isCrouching) ? moveSpeed * sprintMultiplier : moveSpeed;
            if (isCrouching) speed *= 0.6f;

            _rb.linearVelocity = new Vector3(moveDir.x * speed, _rb.linearVelocity.y, moveDir.z * speed);
        }
        else
        {
            _rb.linearVelocity = new Vector3(0, _rb.linearVelocity.y, 0);
        }
    }

    private void UpdateAnimationStates()
    {
        float inputMag = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized.magnitude;
        bool falling = !isGrounded && _rb.linearVelocity.y < -0.1f;
        bool isSprinting = Input.GetKey(KeyCode.LeftShift) && inputMag > 0.1f;

        animator.SetFloat(speedHash, inputMag);
        animator.SetBool(groundedHash, isGrounded);
        animator.SetBool(fallingHash, falling);
        animator.SetBool(sprintHash, isSprinting && !isCrouching);
    }

    private void ExecuteJump()
    {
        animator.SetTrigger(jumpTriggerHash);
        _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z); 
        _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void ToggleCrouch(bool status)
    {
        if (col == null) return;
        isCrouching = status;
        animator.SetBool(crouchHash, isCrouching);
        
        col.height = isCrouching ? crouchHeight : originalHeight;
        col.center = isCrouching ? crouchCenter : originalCenter;
    }

    private void CheckForInteractables()
    {
        float range = 2f;
        Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward, range);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out CollectibleItem item))
            {
                item.Collect();
                break; 
            }
        }
    }
}