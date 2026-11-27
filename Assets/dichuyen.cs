using System.Security.Cryptography.X509Certificates;
using Unity.Cinemachine;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEditor.EditorTools;
using UnityEngine;

public class dichuyen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody2D rb;
    public float tocdo;
    public float speed_bd;
    public float traiphai;
    bool phai = true;
    public bool jump = true;
    public coinmanager dc;
    public bool canmove = true;
    public bool chamdat = true;
    public bool vacham = false;
    public float mot_nua_chieu_cao;
    public SpriteRenderer spriteRenderer;
    public float angle;
    public float slope_force=0;
    public RaycastHit2D hit;
    public bool check = false;
    public bool tang_luc = false;
    public bool canjump = true;
    public bool cham_cau_thang = false;
    public dash dash;
    public bool huy_jump = false;
    public nhay_tuong nt;
    public bool dungyen = false;
    public CinemachineCamera cam;
    public CinemachinePositionComposer camera;
    public thuoc_tinh_main stats;
    public anim_machine animation;
    void Start()
    {
        //spriteRenderer = GetComponent<SpriteRenderer>();
      // mot_nua_chieu_cao =spriteRenderer.bounds.extents.y;
        camera = cam.GetComponent<CinemachinePositionComposer>();
      
}

    // Update is called once per frame
    void Update()
    {
        if (dungyen == false)
        {

            if (Checkdoc())
            {
                animation.anim.SetBool("nhay", false);
            }
            //traiphai = Input.GetAxisRaw("Horizontal");

            if (canmove == true)
            {
                if (dash.isdash == true || nt.active_speed == true)
                {
                    traiphai = transform.localScale.x;
                }
                else
                {
                    if (nt.active_speed == false)
                    {
                        traiphai = Input.GetAxisRaw("Horizontal");
                    }
                }
                if (hit.normal.x != 0) // Kiểm tra nếu đang ở trên dốc
                {
                    // 1. Xác định hướng di chuyển ngang (Input từ người chơi)
                    Vector2 moveDirection = new Vector2(traiphai, 0);

                    // 2. Tính toán Vector hướng dọc theo mặt dốc bằng cách dùng hit.normal
                    // Công thức: Hướng dọc dốc = Hướng ngang - (Hướng ngang chiếu lên Normal) * Normal
                    Vector2 slopeDirection = moveDirection - Vector2.Dot(moveDirection, hit.normal) * hit.normal;

                    if (traiphai != 0)
                    {
                        rb.gravityScale = 1;
                        rb.linearVelocity = slopeDirection * tocdo;
                    }
                    else
                    {
                        // Khi đứng yên trên dốc, triệt tiêu vận tốc để không bị t
                        rb.linearVelocity = Vector2.zero;
                        rb.gravityScale = 0;
                    }
                }
                else
                {
                    if (dash.checkct == false && canmove == true)
                    {
                        rb.gravityScale = 1;
                    }// Trở lại bình thường khi không ở trên dốc
                    if (rb.bodyType == RigidbodyType2D.Dynamic)
                    {
                        rb.linearVelocity = new Vector2(traiphai * tocdo, rb.linearVelocity.y);
                    }
                }
                animation.anim.SetFloat("dichuyen", Mathf.Abs(traiphai));
                if (phai == true && traiphai == -1)
                {
                    transform.localScale = new Vector3(-1, 1, 1);
                    phai = false;
                }
                if (phai == false && traiphai == 1)
                {
                    transform.localScale = new Vector3(1, 1, 1);
                    phai = true;
                }
            }
            else
            {
                animation.anim.SetFloat("dichuyen", 0.1f);
            }
            //else
            //{
            // Nếu không được di chuyển (canMove = false), vận tốc ngang phải bằng 0
            // rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            //}
            
            // khoi chay animation tu dung yen sang di chuyen
        }
        if (tang_luc==true)
        {
            angle = 0;
            rb.linearVelocity += Vector2.down * 1000f;
        }
        float huong = Mathf.Abs(camera.TargetOffset.x);
        camera.TargetOffset.x= huong * transform.localScale.x;
    }
    private void FixedUpdate()
    {
        hit = Physics2D.Raycast(transform.position, Vector2.down, 0.5f, LayerMask.GetMask("Ground"));
        Vector2 slopeNormal = hit.normal;
        angle = Vector2.Angle(slopeNormal, Vector2.up);
        speed_bd = stats.speed_bd;
        tocdo = stats.tocdo;
    }
    public bool checkmatdat()
    {
        if (angle ==0)
       
         return Physics2D.Raycast(transform.position, Vector2.down,  0.08f, LayerMask.GetMask("Ground"));
        else if (angle !=0 || vacham==true)
        return Physics2D.Raycast(transform.position, Vector2.down, 0.5f, LayerMask.GetMask("Ground"));
        else
        return Physics2D.Raycast(transform.position, Vector2.down, 0.08f, LayerMask.GetMask("Ground"));
    }    
    public bool Checkdoc()
    {
        if (jump==false)
        {
            return false;
        }
        
        if (angle != 0)
        {
            return true;
        }
        else return false;
    }
    
    public void OnTriggerEnter2D(Collider2D other)        // huy coin
    {
        if (other.gameObject.CompareTag("tien_te"))
        {
            Destroy(other.gameObject);
            dc.demcoin++;
        }
        if (other.gameObject.CompareTag("con_doc"))
        {
            if (jump == true)
            {
                tang_luc = true;
            }
        }
        if (other.gameObject.CompareTag("ko_nhay"))
        {
                canjump = false;
            
        }
    }
    public void OnTriggerExit2D(Collider2D other)      
    {
        
       
        if (other.gameObject.CompareTag("con_doc"))
        {
            tang_luc = false;
        }
        if (other.gameObject.CompareTag("ko_nhay"))
        {
            canjump = true;
        }
    }
    public void OnCollisionEnter2D(Collision2D other)      // huy coin
    {

        if (other.gameObject.CompareTag("con_doc"))
        {
            vacham = true;
            animation.anim.SetBool("nhay", false);
            animation.anim.SetBool("fall", false);
        }
        if (other.gameObject.CompareTag("cau_thang"))
        {
            cham_cau_thang = true;
        }
        
    }
    public void OnCollisionExit2D(Collision2D other)      // huy coin
    {
        if (other.gameObject.CompareTag("con_doc"))
            vacham = false;
        if (other.gameObject.CompareTag("cau_thang"))
        {
            cham_cau_thang = false;
        }
    }
}
