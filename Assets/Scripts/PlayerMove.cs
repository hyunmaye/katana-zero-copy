using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]

public class PlayerMove : MonoBehaviour
{
    [Header("CommonSetting")]
    [SerializeField]
    private Rigidbody2D rb;
    

    [Header("PlayerMove")]
    public float moveSpeed = 8f;

    [SerializeField]
    private InputActionReference moveAction;

    [Header("PlayerJump")]
    public float jumpPower = 10f;

    [SerializeField]
    private InputActionReference jumpAction;

    [Header("Ground Check")]
   
    [SerializeField] private LayerMask groundLayer;
   
    [SerializeField] private Collider2D groundCheckCollider;

    [Header("Wall")]
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Collider2D wallCheckLeft;
    [SerializeField] private Collider2D wallCheckRight;
    [SerializeField] private float wallHangTime;

    private bool isGrounded;
    private bool isWallLeft;
    private bool isWallRight;
    private bool isWallHang;
    public bool IsWallHang => isWallHang;
    private float wallHangTimer;    
private void Awake()
{
    if (rb == null)
        rb = GetComponent<Rigidbody2D>();

    normalGravity = rb.gravityScale;
    normalDamping = rb.linearDamping;
}

    private void Update()
    {   //이동
        Vector2 moveinput = moveAction.action.ReadValue<Vector2>(); 

        rb.linearVelocity = new Vector2(moveinput.x * moveSpeed, rb.linearVelocity.y);

        //땅 체크
        isGrounded = groundCheckCollider.IsTouchingLayers(groundLayer);
        //점프
        if (jumpAction.action.WasPressedThisFrame() && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
        }
        
        if (jumpAction.action.WasReleasedThisFrame() && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
        //벽타기 
        isWallLeft = wallCheckLeft.IsTouchingLayers(wallLayer);
        isWallRight = wallCheckRight.IsTouchingLayers(wallLayer);
        float moveX = moveinput.x;
        
        
        if (((isWallRight && moveX > 0) || isWallLeft && moveX < 0) && !isGrounded && (moveAction.action.WasPressedThisFrame() || moveAction.action.IsPressed()))
        {
            isWallHang = true;
        }

        if (isGrounded || (!isWallLeft && ! isWallRight))
        {
            isWallHang = false;
            wallHangTimer = wallHangTime;
        }

         
    }
    [SerializeField] private float hangGravityMultiplier = 0.03f;
[SerializeField] private float slideGravityMultiplier = 0.2f;
[SerializeField] private float wallDamping = 6f;

private float normalGravity = 10;
private float normalDamping = 0;
    private void FixedUpdate()
{
    if (isWallHang)
    {
        if (wallHangTimer > 0f)
        {
            // 매달리는 동안 중력을 매우 약하게 적용
            rb.gravityScale = normalGravity * hangGravityMultiplier;
            wallHangTimer -= Time.fixedDeltaTime;
        }
        else
        {
            // 미끄러지기 시작하면 중력을 조금 증가
            rb.gravityScale = normalGravity * slideGravityMultiplier;
        }

        // 벽과의 저항 표현
        rb.linearDamping = normalDamping + wallDamping;
    }
    else
    {
        // 일반 상태로 복원
        rb.gravityScale = normalGravity;
        rb.linearDamping = normalDamping;
    }
}
}
        
        