using Unity.Jobs;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class jump : MonoBehaviour
{
    public dichuyen dc;
    public dash dash;
    public climb_check climb;
    public float do_cao;
    public float fallspeed ;
    public float speedbay;
    public bool coyote_jump = true;
    public float coyote_time = 0.2f;
    public float coyote_counter = 0f;
    public nhay_tuong nhay_tuong;
    public bool check = false;
    public float highspeed;
    public anim_machine animation;
    public thuoc_tinh_main stas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        do_cao = stas.do_cao;
        fallspeed= stas.fallspeed;
        speedbay = stas.speedbay;
        highspeed = stas.highspeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (dc.checkmatdat())
        {
            animation.anim.SetBool("climbground", false);
            coyote_jump = true;
            dc.rb.bodyType = RigidbodyType2D.Dynamic;
            animation.anim.SetBool("nhay", false);
            animation.anim.SetBool("fall", false);
            dc.check = true;
            if (dc.canjump == true)
            {
                dc.jump = true;
            }
            if (Input.GetButtonDown("Jump") && (dc.jump == true && dc.canjump == true && dc.angle == 0 && dash.isdash == false) )
            {
                animation.anim.SetBool("nhay", true);
                dc.rb.gravityScale = 1;
                Jump();
                dc.jump = false;
                check = true;
                coyote_jump = false;
            }
            
        }
        else if (dc.rb.linearVelocityY != 0 && dc.huy_jump == false&&dash.isdash==false)
        {

            dc.check = false;
            dc.tocdo = speedbay;
            animation.anim.SetBool("nhay", true);
            animation.anim.SetBool("fall", true);
            
        }
        else if (dc.angle != 0 || dc.rb.linearVelocityY == 0)
        {
            if (dash.isdash == false)
            {
                dc.tocdo = dc.speed_bd;
            }
            if (animation.anim.GetBool("climbground") == false)
            {
                animation.anim.SetBool("nhay", false);
                animation.anim.SetBool("fall", false);
            }
            
        }
        if (coyote_counter>=coyote_time)
        {
            coyote_jump = false;
            coyote_counter = 0f;
        }
        if (Input.GetButtonDown("Jump") && dc.rb.linearVelocityY <= 0 && coyote_jump == true&&dash.isdash==false)
        {
            animation.anim.SetBool("nhay", true);
            dc.rb.gravityScale = 1;
            Jump();
            dc.jump = false;
            coyote_jump = false;
        }
    }
    private void FixedUpdate()
    {
        if (dc.rb.linearVelocityY<0&&coyote_jump==true&&nhay_tuong.active==false)
        {
            coyote_counter += Time.fixedDeltaTime;
        }
        if (dc.rb.linearVelocityY != 0 && dc.huy_jump == false)
        {
            if (climb.check_climb == false)
            {
                if (dc.rb.linearVelocityY <= 0.5f && dash.checkct == false)
                {
                    dc.rb.linearVelocity += Vector2.zero + Vector2.up * Physics2D.gravity.y * fallspeed * (Time.fixedDeltaTime);
                }
                if (dc.rb.linearVelocityY > 6f)
                {
                    dc.rb.linearVelocity += Vector2.up * Physics2D.gravity.y * highspeed * Time.fixedDeltaTime;
                }
            }
        }
    }
    void Jump()
    {
        //dc.rb.AddForce(Vector2.up * do_cao, ForceMode2D.Impulse);
        dc.rb.linearVelocity= new Vector2(dc.rb.linearVelocityX, do_cao);
    }
}
