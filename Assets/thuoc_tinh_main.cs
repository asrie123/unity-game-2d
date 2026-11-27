using UnityEngine;

public class thuoc_tinh_main : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float tocdo = 6f;  //dichuyen
    public float speed_bd = 6f; //dichuyen
    public int dashspeed = 7;   //dash
    public float jump_height = 15f; // nhay tu tuong nay sang tuong khac
    public float leo_tuong_speed = 2f;  //leo cau thang
    public float do_cao = 5; //jump
    public float fallspeed = 10f; //jump
    public float speedbay = 1f; //jump
    public float highspeed = 1f;  //jump
    public Rigidbody2D rb;
    public float toc_do_hien_tai;
    public float toc_do_roi_hien_tai;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        toc_do_hien_tai = rb.linearVelocityX;
        toc_do_roi_hien_tai = rb.linearVelocityY;
    }
    public int huong()
    {
        if (transform.localScale.x > 0)
            return 1;
        else return -1;
    }
    

}
