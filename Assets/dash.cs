using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Tilemaps;
using UnityEngine;

public class dash : MonoBehaviour
{
    public float dashspeed;
    public dichuyen dc;
    public float timedash;
    public bool isdash = false;
    public float leo_tuong_speed = 2f;
    public bool checkct = false;//check_cau_thang
    public BoxCollider2D box;
    //public float mot_nua_hitbox;
    //public float hitbox_bd;
    //public float vitri_y;
    //public float vitri_ybd;
    public float timeclimb = 0;
    public int solan = 0;
    public climb_check climb;
    public anim_machine animation;
    public thuoc_tinh_main stats;
    public bool check;
    // Start is called once before terst execution of Update after the MonoBehaviour is created
    void Start()
    {
        //box = GetComponent<BoxCollider2D>();
        //hitbox_bd=box.size.y;
        //mot_nua_hitbox = box.size.y * 0.5f;
        //vitri_y = box.offset.y - 0.5f*mot_nua_hitbox;
        //vitri_ybd = box.offset.y;
        dashspeed = stats.dashspeed;
    }

    // Update is called once per frame
    void Update()
    {
        AnimatorStateInfo stateinfo = animation.anim.GetCurrentAnimatorStateInfo(0);
        if (Input.GetKeyDown(KeyCode.LeftShift) && isdash == false&&check==false)
        {


            isdash = true;
        }
        if (check==true)
        {
            isdash = false;
        }
        check = animation.anim.GetBool("climbground");
        if (isdash == true)
        {
            animation.anim.SetBool("dash", true);
            dc.canjump = false;
            dc.tocdo = dashspeed;
            // box.size = new Vector2(box.size.x, mot_nua_hitbox);
            //box.offset = new Vector2(box.offset.x,vitri_y);
        }
        else
        {
            animation.anim.SetBool("dash", false);
            dc.canjump = true;
            // box.offset = new Vector2(box.offset.x, vitri_ybd);
            //box.size = new Vector2(box.size.x, hitbox_bd);
        }
        if (stateinfo.IsName("dashanimation"))
        {
            timedash = stateinfo.normalizedTime;
            if (timedash > 1f)
            {
                isdash = false;
                dc.tocdo = 4;
                timedash = 0;
            }
        }

        if (Input.GetKeyDown(KeyCode.R) && dc.cham_cau_thang == true)
        {
            solan++;
            checkct = true;
            isdash = false;
            dc.rb.linearVelocity = Vector2.zero;

        }
        if (solan >= 2|| check ==true )
        {
            checkct = false;
            solan = 0;
        }

        if (checkct == true)
        {
            animation.anim.SetBool("nhay", false);
            animation.anim.SetBool("fall", false);
            dc.rb.bodyType = RigidbodyType2D.Dynamic;
            animation.anim.SetBool("climb", true);
            animation.anim.SetFloat("lenxuong", 0f);
            dc.rb.gravityScale = 0;
            if (Input.GetKey(KeyCode.W))
            {
                timeclimb += 0.01f;
                if (timeclimb > 0.001f)
                {

                    animation.anim.SetFloat("lenxuong", 1f);
                    dc.rb.linearVelocity += Vector2.up * leo_tuong_speed;
                    timeclimb = -0.02f;
                }
                else
                {
                    animation.anim.SetFloat("lenxuong", 0f);
                    dc.rb.linearVelocity = Vector2.zero;
                }

            }
            if (Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S))
            {
                timeclimb = 0;
                animation.anim.SetFloat("lenxuong", 0f);
                dc.rb.linearVelocity = Vector2.zero;
            }
            if (Input.GetKey(KeyCode.S))
            {
                timeclimb += 0.01f;
                if (timeclimb > 0.001f)
                {
                    animation.anim.SetFloat("lenxuong", 1f);
                    dc.rb.linearVelocity += Vector2.down * leo_tuong_speed;
                    timeclimb = -0.02f;
                }
                else
                {
                    animation.anim.SetFloat("lenxuong", 0f);
                    dc.rb.linearVelocity = Vector2.zero;
                }


            }


        }
        if (dc.cham_cau_thang == false || checkct == false)
        {
            animation.anim.SetBool("climb", false);
            if (climb.check_climb == false)
            {
                dc.canmove = true;
            }
            if (dc.angle == 0)
            {
                dc.rb.gravityScale = 1;
            }
            checkct = false;
        }

    }
}
