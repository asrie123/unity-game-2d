using UnityEngine;

public class clim_checkv2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public dichuyen dc;
    public CircleCollider2D circle;
    void Start()
    {
        dc = GetComponentInParent<dichuyen>();
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    
    
}
