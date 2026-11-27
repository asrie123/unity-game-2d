using UnityEngine;
using UnityEngine.EventSystems;

public class heath_bar_enemy : MonoBehaviour
{
    public float delay_time;
    public bool vacham;
    public bool delay_start;
    public thuoc_tinh_quai thuoc_Tinh_Quai;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void FixedUpdate()
    {
        vacham = Physics2D.OverlapCircle(transform.position, thuoc_Tinh_Quai.spriteRenderer.bounds.extents.x, LayerMask.GetMask("player"));
        if (vacham == true)
        {
           
            if (delay_time == 0)
            {
                thuoc_Tinh_Quai.health_bar -= 10;
                delay_start = true;
                
            }
        }
       
        if (delay_start == true)
        {
            delay_time += Time.deltaTime;
        }
        if(delay_time>1f)
        {
            delay_time = 0;
            delay_start = false;
        }
    }
    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, thuoc_Tinh_Quai.spriteRenderer.bounds.extents.x);
    }

}
