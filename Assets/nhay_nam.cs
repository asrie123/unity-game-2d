using Unity.Jobs;
using Unity.VisualScripting;
using UnityEngine;

public class nhay_nam : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float nam_force = 10f;
    public jump jump;
    public dichuyen dc;
    public anim_machine animation;
    public bool hit_nam;
    private float giatoc;
    public float falltime;
    public float falltime_limit;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(hit_nam)
        {
            Jump();
        }    
    }
    private void FixedUpdate()
    {
        hit_nam = Physics2D.OverlapCircle(dc.transform.position,0.15f, LayerMask.GetMask("nam_nhay"));
        if(dc.rb.linearVelocityY<=0&&falltime<falltime_limit)
        {
            falltime += 0.08f;
        }
        if(dc.checkmatdat())
        {
            falltime = 0;
        }
    }
    private void ve()  
    {
        Debug.DrawRay(dc.transform.position, Vector2.down*0.5f,Color.green);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(dc.transform.position, 0.15f);
    }
    void Jump()
    {
        //dc.rb.AddForce(Vector2.up * do_cao, ForceMode2D.Impulse);
        animation.anim.SetBool("nhay", false);
        animation.anim.SetBool("fall", false);
        giatoc = dc.rb.linearVelocityY;
        dc.rb.linearVelocity = new Vector2(dc.rb.linearVelocityX, nam_force+falltime*3f);
    }
}
