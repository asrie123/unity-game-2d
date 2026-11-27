using Unity.VisualScripting;
using UnityEngine;

public class enemy_chase : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float chieudairay=5f;
    public bool meet_player;
    public thuoc_tinh_quai thuoc_Tinh_Quai;
    public di_chuyen_mob dc;
    private int huong_ray;
    public float time_chasing = 5f;
    public Transform trans;
    public float limit_chase_left;
    public float limit_chase_right;
    public bool da_gap = false;
    public bool stop_chase = false;
    void Start()
    {
        limit_chase_left = transform.position.x-10f;
        limit_chase_right = transform.position.x + 10f;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (transform.localScale.x > 0)
        {
            huong_ray = 1;
        }
        else
        {
            huong_ray = -1;
        }
        meet_player = Physics2D.Raycast(transform.position, Vector2.left * huong_ray, chieudairay, LayerMask.GetMask("player"));
        Debug.DrawRay(transform.position, Vector2.left * chieudairay*huong_ray, Color.red);
        if(meet_player==true)
        {
            thuoc_Tinh_Quai.ischasing = true;
            time_chasing = 5f;
            thuoc_Tinh_Quai.rb.linearVelocity = new Vector2(-thuoc_Tinh_Quai.speed*huong_ray, 0);
            da_gap = true;
            stop_chase = false;
        }
        else
        {
            if(time_chasing>0&&da_gap==true&&stop_chase==false)
            {
                time_chasing -= Time.deltaTime;
                thuoc_Tinh_Quai.ischasing = true;
            }
            else
            {
                thuoc_Tinh_Quai.ischasing = false;
                time_chasing = 0;
                da_gap = false;
            }
               
            //thuoc_Tinh_Quai.rb.linearVelocity = Vector2.zero;
        }
    }
    public void drawray()
    {
        Debug.DrawRay(transform.position, Vector2.left*10f,Color.red);
    }
    private void FixedUpdate()
    {
        
        if (thuoc_Tinh_Quai.ischasing == true&&stop_chase==false)
        {
            thuoc_Tinh_Quai.target_point = trans.position.x;
            dc.dichuyenrandomver2();
            if (transform.position.x < limit_chase_left || transform.position.x > limit_chase_right)
            {
                dc.tim_target_point();
                thuoc_Tinh_Quai.ischasing = false;
                stop_chase = true;
            }
        }
        if(stop_chase==true)
        {
            dc.dichuyenrandomver2();
            if(Mathf.Abs(transform.position.x-thuoc_Tinh_Quai.target_point)<0.2f)
            {
                stop_chase = false;
            }
            else
            {
                dc.delay_dichuyen = 0;
            }
        }
    }
    
}
