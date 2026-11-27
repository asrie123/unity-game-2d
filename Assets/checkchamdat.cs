using UnityEngine;

public class checkchamdat : MonoBehaviour
{
    public dichuyen dc;
    public bool check=false;
    public anim_machine animation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dc = transform.parent.GetComponent<dichuyen>();
        animation = transform.parent.GetComponent<anim_machine>();
    }

    // Update is called once per frame
    void Update()
    {
        if (check == true)
        {
            if (dc.chamdat == true)
            {
                animation.anim.SetBool("nhay", false);
                check = false;
            }
        }
    }
    public void OnTriggerEnter2D(Collider2D bc)
    {
        if (bc.gameObject.CompareTag("matdat"))
        {
            check = true;
            dc.chamdat = true;
            dc.jump = true;
            dc.canmove = true;
        }
    }
}
