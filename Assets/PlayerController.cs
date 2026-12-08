using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    float jumpForce = 1000;

    [SerializeField]
    float walkSpeed = 50;

    [SerializeField]
    Transform groundChecker;

    [SerializeField]
    LayerMask groundLayer;

    float movementX = 0;
    float horizontal;

    Rigidbody2D rb;

    private bool isWallSliding;
    private float wallSlidingSpeed = 2f;

    private bool isWallJumping;
    private bool jumpPressed;
    private Collider2D lastWallJumpedFrom;
    
    private float wallJumpingDirection;
    private float wallJumpingTime = 0.2f;
    private float wallJumpingCounter;
    private float wallJumpingDuration = 0.4f;
    private Vector2 wallJumpingPower = new Vector2(8f, 16f);

    [SerializeField]
    private Transform wallCheck;

    [SerializeField]
    private LayerMask wallLayer;



    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundChecker.position, 0.2f, groundLayer);
    }

    private bool isWalled()
    {
        return Physics2D.OverlapCircle(wallCheck.position, 0.2f, wallLayer);
    }

    private void WallSlide()
    {
        Collider2D currentWall = Physics2D.OverlapCircle(wallCheck.position, 0.2f, wallLayer);

        if (currentWall != null && currentWall != lastWallJumpedFrom
        && !IsGrounded() && movementX != 0f && !isWallJumping)
        {
            isWallSliding = true;
            
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -wallSlidingSpeed, float.MaxValue));
        }
        else
        {
            isWallSliding = false;
        }
        // if (isWalled() && !IsGrounded() && movementX != 0f)
        // {
        //     isWallSliding = true;
        //     rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -wallSlidingSpeed, float.MaxValue));
        // }
        // else
        // {
        //     isWallSliding = false;
        // }
    }

    private void WallJump()
    {
        Collider2D currentWall = Physics2D.OverlapCircle(wallCheck.position, 0.2f, wallLayer);

         if (isWallSliding)
         {
            wallJumpingCounter = wallJumpingTime;

            // försök att bestämma väggens riktning.
            wallJumpingDirection = currentWall.bounds.center.x < transform.position.x ? 1f : -1f;
         }
         else
         {
            wallJumpingCounter -= Time.deltaTime;
         }

        if (jumpPressed && wallJumpingCounter > 0f)
        {
            isWallJumping = true;

            lastWallJumpedFrom = currentWall;
            rb.linearVelocity = new Vector2(wallJumpingDirection * wallJumpingPower.x, wallJumpingPower.y);

            FlipWallCheck();

            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            sr.flipX = wallJumpingDirection < 0;

            wallJumpingCounter = 0f;
            jumpPressed = false;

            CancelInvoke(nameof(StopWallJumping));
            Invoke(nameof(StopWallJumping), wallJumpingDuration);
        }
        if (IsGrounded())
        {
            lastWallJumpedFrom = null;
        }
    }
    // DJÄVULEN ÄR DÖD!!!!!!!!!!
    
    private void StopWallJumping()
    {
        isWallJumping = false;
    }

    private void FlipWallCheck()
    {
        Vector3 localPosition = wallCheck.localPosition;
        localPosition.x = Mathf.Abs(localPosition.x) * (GetComponentInChildren<SpriteRenderer>().flipX ? -1 : 1);
        wallCheck.localPosition = localPosition;
    }
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        
        WallSlide();
        WallJump();

        if (!isWallJumping)
        {
            rb.linearVelocityX = movementX * walkSpeed;
        }
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            if (IsGrounded())
            {
                rb.AddForce(Vector2.up * jumpForce);
            }
            else
            {
                jumpPressed = true;
            }
        }
    }

    void OnMove(InputValue value)
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();

        movementX = value.Get<Vector2>().x;

        if (movementX > 0)
        {
            sr.flipX = false;
        }
        if (movementX < 0)
        {
            sr.flipX = true;
        }
        FlipWallCheck();
    }
}
