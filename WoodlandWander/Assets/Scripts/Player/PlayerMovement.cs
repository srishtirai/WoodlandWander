using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Animation references
    private Animator animator;
    
    // Movement variables
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float maxJumpHeight = 2f;
    private float horizontalInput;
    private bool facingRight = true;
    private bool isJumping = false;
    private Rigidbody2D rb;
    private float startYPosition;
    
    // Screen boundaries
    private float minY;
    private Camera mainCamera;
    private float screenHalfHeight;
    
    // Animation parameter names
    private const string IS_WALKING = "isWalking";
    private const string IS_JUMPING = "isJumping";
    
    // Ground level position
    private const float GROUND_LEVEL = -2.05f;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        
        mainCamera = Camera.main;
        screenHalfHeight = mainCamera.orthographicSize;
        minY = -screenHalfHeight + 1f;
        
        // Set initial position and animation
        transform.position = new Vector3(transform.position.x, GROUND_LEVEL, transform.position.z);
        animator.SetBool(IS_JUMPING, false);
        animator.SetBool(IS_WALKING, false);
    }

    void Update()
    {
        // Get player input
        horizontalInput = Input.GetAxis("Horizontal");
        
        // FIX #2: Always allow direction changes regardless of state
        HandleFlipping();
        
        // Handle jumping
        if (Input.GetButtonDown("Jump") && !isJumping)
        {
            StartJump();
        }
        
        // Check if we should end jump
        if (isJumping)
        {
            // Apply more upward force while space is held (for higher jump)
            if (Input.GetButton("Jump") && transform.position.y < startYPosition + maxJumpHeight)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 0.5f);
            }
            
            // Explicitly check if we've landed
            if (rb.linearVelocity.y <= 0 && transform.position.y <= GROUND_LEVEL)
            {
                EndJump();
            }
        }
        
        // Handle horizontal movement
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        
        // Handle walking animation - ONLY if not jumping
        if (!isJumping)
        {
            animator.SetBool(IS_WALKING, Mathf.Abs(horizontalInput) > 0.1f);
        }
        
        // Prevent falling below screen
        EnsureAboveMinimumY();
    }
    
    void StartJump()
    {
        isJumping = true;
        startYPosition = transform.position.y;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        animator.SetBool(IS_JUMPING, true);
        animator.SetBool(IS_WALKING, false);
    }
    
    void EndJump()
    {
        isJumping = false;
        transform.position = new Vector3(transform.position.x, GROUND_LEVEL, transform.position.z);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        animator.SetBool(IS_JUMPING, false);
        
        // Set walking animation based on horizontal input
        if (Mathf.Abs(horizontalInput) > 0.1f)
        {
            animator.SetBool(IS_WALKING, true);
        }
        else
        {
            animator.SetBool(IS_WALKING, false);
            // Explicitly trigger idle animation by ensuring both states are false
            animator.SetBool(IS_JUMPING, false);
        }
    }

    // Separated flipping logic so it works regardless of jumping state
    void HandleFlipping()
    {
        if (horizontalInput > 0 && !facingRight)
        {
            FlipCharacter();
        }
        else if (horizontalInput < 0 && facingRight)
        {
            FlipCharacter();
        }
    }
    
    void EnsureAboveMinimumY()
    {
        if (transform.position.y < minY)
        {
            transform.position = new Vector3(transform.position.x, minY, transform.position.z);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            EndJump();
        }
    }
    
    void FlipCharacter()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}