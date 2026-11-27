using UnityEngine;

public class dichuyenver2 : MonoBehaviour
{
    public Rigidbody2D rb;
    public int tocdo = 4;
    public float do_cao = 5;
    public LayerMask groundLayer;

    private float traiphai;
    private bool phai = true;
    private bool isGrounded;
    private float mot_nua_chieu_cao;
    private SpriteRenderer spriteRenderer;

    public Animator anim;
    public coinmanager dc;

    private Vector2 slopeNormal;
    private float slopeAngle;
    private bool isOnSlope;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mot_nua_chieu_cao = spriteRenderer.bounds.extents.y;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        traiphai = Input.GetAxisRaw("Horizontal");

        // 2. Kiểm tra mặt đất & dốc
        CheckGroundStatus();

        // 3. Xử lý Quay mặt (Flip)
        Flip();

        // 4. Xử lý Nhảy (Input)
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            Jump();
        }

        // 5. Cập nhật Animation
        anim.SetFloat("dichuyen", Mathf.Abs(traiphai));
        anim.SetBool("nhay", !isGrounded);
    }
    void FixedUpdate()
    {
        // Xử lý di chuyển vật lý ở FixedUpdate
        ApplyMovement();
    }

    void CheckGroundStatus()
    {
        // Bắn tia Raycast để kiểm tra mặt đất
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, mot_nua_chieu_cao + 0.2f, groundLayer);

        if (hit.collider != null)
        {
            isGrounded = true;
            slopeNormal = hit.normal;
            slopeAngle = Vector2.Angle(slopeNormal, Vector2.up);
            isOnSlope = slopeAngle != 0 && slopeAngle < 45f; // Giới hạn góc leo dốc
        }
        else
        {
            isGrounded = false;
            isOnSlope = false;
            slopeAngle = 0;
        }
    }

    void ApplyMovement()
    {
        if (isGrounded && isOnSlope)
        {
            // Tính hướng di chuyển dọc theo mặt dốc bằng Vector2.Dot
            Vector2 moveDir = new Vector2(traiphai, 0);
            Vector2 slopeDir = moveDir - Vector2.Dot(moveDir, slopeNormal) * slopeNormal;

            if (traiphai != 0)
            {
                rb.linearVelocity = slopeDir * tocdo;
                rb.gravityScale = 1; // Đang đi thì bật trọng lực nhẹ
            }
            else
            {
                // Đứng yên trên dốc thì khóa chặt để không trượt
                rb.linearVelocity = Vector2.zero;
                rb.gravityScale = 0;
            }
        }
        else
        {
            // Di chuyển trên mặt phẳng hoặc trên không
            rb.gravityScale = 1;
            rb.linearVelocity = new Vector2(traiphai * tocdo, rb.linearVelocity.y);
        }
    }

    void Jump()
    {
        rb.gravityScale = 1; // Luôn bật lại trọng lực khi nhảy
        // Reset vận tốc Y trước khi nhảy để cú nhảy luôn đạt độ cao chuẩn
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(Vector2.up * do_cao, ForceMode2D.Impulse);
    }

    void Flip()
    {
        if (phai && traiphai < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            phai = false;
        }
        else if (!phai && traiphai > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
            phai = true;
        }
    }

    // Xử lý va chạm Coin
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("tien_te"))
        {
            Destroy(other.gameObject);
            if (dc != null) dc.demcoin++;
        }
    }
}
