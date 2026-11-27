using JetBrains.Annotations;
using UnityEngine;

public class di_chuyen_mob : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public float gioi_han_trai;
    public float gioi_han_phai;
    //private float chance=-1;
    public float delay_dichuyen;
    public thuoc_tinh_quai thuoc_Tinh_Quai;
    //public bool cam_doi_huong;
    //public float doi_huong;
    //public float bonus_time=0f;
    public int random_time_start;
    public bool lay_time;
    //public bool left;
    //public bool right;
    public float search_target_point;
    public bool laytime2=true;// 0 la trai 1 la phai
    public bool iswating = false;
    private bool mat_dau;
    private bool da_gap;
    void Start()
    {
        thuoc_Tinh_Quai.vitri_dichuyen = transform.position.x;
        gioi_han_phai = thuoc_Tinh_Quai.vitri_dichuyen + 8f;
        gioi_han_trai = thuoc_Tinh_Quai.vitri_dichuyen - 8f;
        random_time_start = Random.Range(2, 4);
        thuoc_Tinh_Quai.target_point = Random.Range(gioi_han_trai, gioi_han_phai);
    }

    // Update is called once per frame
    void Update()
    {
        //if (transform.position.x ) ;
        if (thuoc_Tinh_Quai.ischasing == true)
        {
            delay_dichuyen = 0;
            iswating = true;
            laytime2 = true;
            da_gap = true;
        }
        else
        {
            
            if (Mathf.Abs(thuoc_Tinh_Quai.target_point - transform.position.x) < 0.1f)
            {
                iswating = true;
                thuoc_Tinh_Quai.rb.linearVelocity = Vector2.zero;
                //left = false;
                //right = false;

                if (laytime2)
                {
                    delay_dichuyen = 0;
                    laytime2 = false;
                }
                delay_dichuyen += Time.deltaTime;
                if (delay_dichuyen >= random_time_start) //+ 3*(1+bonus_time))//het dung yen
                {
                    random_time_start = Random.Range(2, 4);
                    laytime2 = true;
                    tim_target_point();
                    delay_dichuyen = 0;
                    iswating = false;
                }
            }
        }
    }
    private void FixedUpdate()
    {
        if (iswating == false&&thuoc_Tinh_Quai.ischasing==false)
        {
            dichuyenrandomver2();
        }

    }
           
    public void dichuyenrandomver2()
    {
        
        if (transform.position.x < thuoc_Tinh_Quai.target_point)
        {
            dichuyenphai();
        }
        if (transform.position.x > thuoc_Tinh_Quai.target_point)
        {
            dichuyentrai();
        }
    }
    public void tim_target_point()
    {
        for(int i=0;i<3;i++)
        {
            search_target_point = Random.Range(gioi_han_trai, gioi_han_phai);
            if (Mathf.Abs(search_target_point - transform.position.x) >= 5f)
            {
                thuoc_Tinh_Quai.target_point = search_target_point; 
                break;
            }
                
        }    
    }    
    public void dichuyentrai()
    {
        thuoc_Tinh_Quai.rb.linearVelocity = new Vector2(-thuoc_Tinh_Quai.speed, 0f);
        if (transform.localScale.x<0)
        {
            transform.localScale = new Vector3(-transform.localScale.x,transform.localScale.y, 1);
        }
    }
    public void dichuyenphai()
    {
        thuoc_Tinh_Quai.rb.linearVelocity = new Vector2(thuoc_Tinh_Quai.speed, 0f);
        if (transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, 1);
        }
    }
}
/*if (cam_doi_huong==false)
      {
          lay_time = true;
      }*/
//delay_dichuyen += Time.fixedDeltaTime;
/* if (delay_dichuyen < random_time_start + bonus_time && cam_doi_huong == false)// dichuyen random
 {
     if (chance == -1)
     {
         chance = Random.value;
     }
     dichuyenrandom();
 }*/
/*if (delay_dichuyen >=  random_time_start+ bonus_time)//dung yen
           {
               thuoc_Tinh_Quai.rb.linearVelocity = Vector2.zero;
               left = false;
               right = false;
               cam_doi_huong = false;
           }*/
/*if (delay_dichuyen >= random_time_start) //+ 3*(1+bonus_time))//het dung yen
{
    //delay_dichuyen = 0;
    delay_dichuyen = 0;
    chance = -1;
    bonus_time = Random.Range(1f,2f);
    random_time_start = Random.Range(2, 4);
    laytime2 = true;
    dichuyenrandomver2();
}
if (transform.position.x < gioi_han_trai)
{
    cam_doi_huong = true;
    doi_huong = Random.Range(0f,1f);

    if (lay_time == true)
    {
        delay_dichuyen = 0;
        thuoc_Tinh_Quai.rb.linearVelocity = Vector2.zero;
        lay_time = false;
    }
    if (doi_huong>0.8f)
    {
        right=true;
        random_time_start = Random.Range(3, 5);
    }
    else if(doi_huong<=0.8f&&doi_huong>=0f)
    {
        if(delay_dichuyen>3)
        {
            right = true;
            random_time_start = Random.Range(3, 5);
            delay_dichuyen = 0;

        }
    }
}
if (transform.position.x > gioi_han_phai)
{
    cam_doi_huong = true;

    if(lay_time==true)
    {
        delay_dichuyen = 0;
        thuoc_Tinh_Quai.rb.linearVelocity = Vector2.zero;
        lay_time = false;
        doi_huong = Random.Range(0f, 1f);
    }
    if (doi_huong > 0.8f)
    {
        left=true;
        random_time_start = Random.Range(3, 5);
    }
    else if (doi_huong<=0.8f && doi_huong>=0)
    {
        if (delay_dichuyen > 3)
        {
            left=true;
            delay_dichuyen = 0;
            random_time_start = Random.Range(3, 5);
        }
    }

}
if (delay_dichuyen < random_time_start + bonus_time && cam_doi_huong == true)// di chuyen ve lai khi gap duong cut
{
    if(left)
    {
        dichuyentrai();

    }
    if(right)
    {
        dichuyenphai();
    }
}*/


/*public void dichuyenrandom()
{

    if(chance <0.5f&&chance>=0f)
    {
        dichuyentrai();
    }
    else if (chance>=0.5f)
    { 
        dichuyenphai();
    }    
}*/
