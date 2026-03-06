using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 6f;
    public float accel = 25f;
    public float decel = 35f;

    [Header("Jump")]
    public float jumpForce = 10f;

    [Header("Checks")]
    public LayerMask groundLayer;
public LayerMask wallLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;

    public Transform wallCheckRight;
    public Transform wallCheckLeft;
    public float wallCheckRadius = 0.15f;

    [Header("Wall Slide / Jump")]
    public float wallSlideSpeed = 2.5f;
    public Vector2 wallJumpForce = new Vector2(8f, 10f);
    public float wallJumpLockTime = 0.15f;

    private GameManager gameManager;
    private Rigidbody2D rb;
    private float inputX;

    private bool isGrounded;
    private bool onWallRight;
    private bool onWallLeft;
    private bool wallSliding;

    private bool facingRight = true;
    private float wallJumpLockCounter = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Update()
    {

        Debug.Log("isGrounded=" + isGrounded);
        inputX = Input.GetAxisRaw("Horizontal");

        // checks
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
onWallRight = Physics2D.OverlapCircle(wallCheckRight.position, wallCheckRadius, wallLayer);
onWallLeft  = Physics2D.OverlapCircle(wallCheckLeft.position, wallCheckRadius, wallLayer);

        // facing
        if (inputX > 0 && !facingRight) Flip();
        else if (inputX < 0 && facingRight) Flip();

        // wall slide: havada + herhangi bir duvara temas
        wallSliding = !isGrounded && (onWallRight || onWallLeft);

        // jump
        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else if (wallSliding)
            {
                // hangi duvardayız?
                int wallDir = onWallRight ? 1 : -1; // sağ duvar: +1, sol duvar: -1
                // zıplama: duvardan ters tarafa it
                rb.linearVelocity = new Vector2(-wallDir * wallJumpForce.x, wallJumpForce.y);
                wallJumpLockCounter = wallJumpLockTime;
            }
        }
    }

    private void FixedUpdate()
    {
        // duvar zıplaması sonrası kısa süre input kilidi
        if (wallJumpLockCounter > 0)
        {
            wallJumpLockCounter -= Time.fixedDeltaTime;
        }
        else
        {
            // akıcı hızlanma/yavaşlama
            float targetSpeed = inputX * moveSpeed;
            float speedDiff = targetSpeed - rb.linearVelocity.x;
            float rate = (Mathf.Abs(targetSpeed) > 0.01f) ? accel : decel;
            rb.AddForce(new Vector2(speedDiff * rate, 0f));
        }

        // WALL SLIDE davranışı
        if (wallSliding)
        {
            // duvara doğru itme varsa X hızını kes (yapışmayı bitiren kritik satır)
            if (onWallRight && inputX > 0) rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (onWallLeft  && inputX < 0) rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            // aşağı düşüş hızını sınırla (kayma)
            if (rb.linearVelocity.y < -wallSlideSpeed)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, -wallSlideSpeed);
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 s = transform.localScale;
        s.x *= -1;
        transform.localScale = s;
    }

private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("KillZone"))
    {
        gameManager.PlayerDied();
    }
    else if (collision.CompareTag("Goal"))
    {
        gameManager.FinishLevel();
    }
}
}
