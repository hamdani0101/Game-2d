using UnityEngine;

public class Player : Entity
{
    [Header("Movement details")]
    [SerializeField] protected float moveSpeed = 3.5f;
    [SerializeField] private float jumpForce = 8f;
    private bool canJump = true;
    private float xInput;

    private bool jumpPressed;
    private bool attackPressed;



    protected override void Update()
    {
        base.Update();
        HandleInput();
    }

    protected override void HandleAttack()
    {
        if (isGrounded)
        {
            anim.SetTrigger("attack");
        }
    }

    protected override void HandleMovement()
    {
        if (canMove)
        {
            rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    protected override void HandleCollisions()
    {
        base.HandleCollisions();
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
    }

    private void HandleInput()
    {
        #if UNITY_ANDROID || UNITY_IOS

            HandleMobileInput();

        #elif UNITY_WEBGL && !UNITY_EDITOR

            if (DeviceDetector.IsMobile())
                HandleMobileInput();
            else
                HandlePCInput();

        #else

            HandlePCInput();
            
        #endif
    }

    private void HandleMobileInput()
    {
        // ===== MOBILE =====
        xInput = 0;

        if (MobileInput.moveLeft)
            xInput = -1;

        if (MobileInput.moveRight)
            xInput = 1;

        if (MobileInput.jump && !jumpPressed)
        {
            TryTojump();
            jumpPressed = true;
        }

        if (!MobileInput.jump)
            jumpPressed = false;

        if (MobileInput.attack && !attackPressed)
        {
            HandleAttack();
            attackPressed = true;
        }

        if (!MobileInput.attack)
            attackPressed = false;
    }

    private void HandlePCInput()
    {
         // ===== PC =====
        xInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TryTojump();
        }

        if (Input.GetMouseButtonDown(0))
        {
            HandleAttack();
        }
    }

    private void TryTojump()
    {
        if (isGrounded && canJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
    
    public override void EnableMovement(bool enable)
    {
        base.EnableMovement(enable);
        canJump = enable;
    }

    override protected void Die()
    {
        base.Die();
        UI.instance.EnableGameOverUi();
    }

    private void LateUpdate()
    {
        KeepPlayerInsideScreen();
    }

    private void KeepPlayerInsideScreen()
    {
        Camera cam = Camera.main;

        if (cam == null)
            return;

        Vector3 min = cam.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 max = cam.ViewportToWorldPoint(new Vector3(1, 1, 0));

        Vector3 pos = transform.position;

        // Keep player inside left/right screen
        float halfWidth = GetComponent<Collider2D>().bounds.extents.x;

        pos.x = Mathf.Clamp(
            pos.x,
            min.x + halfWidth,
            max.x - halfWidth
        );

        transform.position = pos;
    }
}
