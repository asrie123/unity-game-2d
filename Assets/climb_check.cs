using JetBrains.Annotations;
using UnityEngine;

public class climb_check : MonoBehaviour
{
    public dichuyen dc;
    public float radius = 4f;
    public BoxCollider2D box;
    public float time;
    public Vector2 offset2;
    private Vector2 offsetbd;
    private Vector2 offsetls;
    public bool kichhoat = false;
    public dash dash;
    public anim_machine animation;
    public Collider2D check_climb;
    public bool huy_climb = false;
    public Vector2 vi_tri_va_cham;
    public float chieu_cao;
    public float chieu_rong;
    public float gt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dc = GetComponentInParent<dichuyen>();
        
    }

    // Update is called once per frame
    void Update()
    {
        check_climb = Physics2D.OverlapCircle(transform.position, radius, LayerMask.GetMask("Ground"));
        
        if (huy_climb == false)
        {
            if (check_climb == true)
            {
                chieu_cao = check_climb.bounds.size.y;
                chieu_rong = check_climb.bounds.size.x*0.5f;
                gt = check_climb.transform.position.x - chieu_rong;
                dc.canmove = false;
                animation.anim.SetBool("climbground", true);
                dc.rb.bodyType = RigidbodyType2D.Static;
                dc.rb.gravityScale = 0;
                animation.anim.SetBool("nhay", true);
                animation.anim.SetBool("fall", true);
                vi_tri_va_cham.x = check_climb.transform.position.x-dc.stats.huong()*(chieu_rong+0.44971f);
                vi_tri_va_cham.y = check_climb.transform.position.y + check_climb.bounds.size.y * 0.5f-1.15f;
                dc.transform.position = vi_tri_va_cham;
                //dc.anim.SetBool("nhay", false);
            }
        }

        AnimatorStateInfo stateInfo = animation.anim.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("climb"))
        {
            time = stateInfo.normalizedTime;
            // In ra liên tục để xem số nó nhảy thế nào

            if (time >= 1f)
            {
                //Debug.Log("DUNG DIEU KIEN ROI! KICH HOAT THOI!");
                kichhoat = true;
            }
            if (time<1f)
            {
                offsetbd = dc.transform.position;
                offsetls.x = offsetbd.x + offset2.x * dc.stats.huong();
                offsetls.y = offsetbd.y + offset2.y;
            }    
        }

        if (kichhoat == true)
        {
            
            dc.transform.position = offsetls;
        
            animation.anim.SetBool("climbground", false);


            dc.rb.bodyType = RigidbodyType2D.Dynamic;
                
            dc.canmove = true;
            dc.rb.gravityScale = 1;

            kichhoat = false;
        }

      
  
    }
   
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, radius);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("matdat"))
        {
            huy_climb = true;
        }
        if (collision.gameObject.CompareTag("cau_thang"))
        {
            huy_climb = true;
        }
        if (collision.gameObject.CompareTag("con_doc"))
        {
            huy_climb = true;
        }
        if ((collision.gameObject.CompareTag("tuong_bam")))
        {
            huy_climb = true;
        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("matdat"))
        {
            huy_climb = false;
        }
        //if (collision.gameObject.CompareTag("cau_thang"))
        //{
            //dc.huy_climb = false;
        //}
        if (collision.gameObject.CompareTag("con_doc"))
        {
            huy_climb = false;
        }
        
    }
    //private void FixedUpdate()
    //{
       // if (dc.huy_climb == false && dc.check_climb == true)
        //{
            //time += 0.02f;
       // }


    //}

}
