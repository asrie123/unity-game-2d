using UnityEditorInternal;
using UnityEngine;

public class nhay_tuong : MonoBehaviour
{
    public dichuyen dc;
    public bool leo_tuong = false;
    public float time;
    public bool active;
    public bool jump_tuong = false;
    public bool active_speed = false;
    public bool check;
    public jump jump;
    public float jump_height;
    public bool nay = false;
    public bool kh=true;
    public thuoc_tinh_main stats;
    public anim_machine animation;
    public climb_check climb;
    void Start()
    {
        jump_height = stats.jump_height;
    }

    
    void Update()
    {
        check = animation.anim.GetBool("climbground");
        AnimatorStateInfo stateinfo = animation.anim.GetCurrentAnimatorStateInfo(0);
        if (dc.dungyen == false)
        {
            if (dc.rb.linearVelocityY != 0 && leo_tuong == true)
            {
                if (stateinfo.IsName("fall animation"))
                {
                    animation.anim.SetBool("bamtuong", true);
                    
                }
                active = animation.anim.GetBool("bamtuong");
                if (active == true)
                {
                    climb.huy_climb = true;
                    dc.rb.linearVelocity = Vector2.zero + Vector2.down * 0.2f;
                    kh = true;
                    if (Input.GetKeyDown(KeyCode.Space))
                    {
                        jump_tuong = true;
                    }
                }
                //else
                //{
                //dc.anim.SetBool("bamtuong", true);
                // dc.rb.linearVelocity = Vector2.zero + Vector2.down * 0.2f;
                //}
            }
            else
            {
                dc.huy_jump = false;
                animation.anim.SetBool("bamtuong", false);
                jump_tuong = false;
            }
            if (jump_tuong == true)
            {
                jumptuong();
                active_speed = true;
                //dc.transform.localScale = new Vector3(-dc.transform.localScale.x, dc.transform.localScale.y, dc.transform.localScale.z);
            }
         

            if (active_speed == true&&check==false)
            {
                if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
                {
                    active_speed = false;
                }
                dc.rb.linearVelocityX = dc.transform.localScale.x * dc.tocdo;
                climb.huy_climb = false;
            }
            if (dc.rb.linearVelocityY == 0)
            {
                animation.anim.SetBool("bamtuong", false);
                active_speed = false;
                jump_tuong = false;
                kh = true;
            }
        }
        //if (nay==true)
       // {
         //   dc.rb.AddForce(Vector2.up*jump_height, ForceMode2D.Impulse);
          //  nay = false;
       // }
        
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("tuong_bam"))
        {
            leo_tuong = true;
        }    
        //if (collision.gameObject.CompareTag("cho_nay"))
        //{
         //   nay = true;
        //}    

    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("tuong_bam"))
        {
            leo_tuong = false;
        }
    }
    private void jumptuong()
    {
        
        dc.rb.AddForce(Vector2.up * jump.do_cao, ForceMode2D.Impulse);
        if (kh == true)
        {
            dc.transform.localScale = new Vector3(-dc.transform.localScale.x, dc.transform.localScale.y, dc.transform.localScale.z);
            kh = false;
        }
        dc.rb.linearVelocityX = dc.transform.localScale.x * dc.tocdo;
        jump.coyote_jump = false;
    }
}
