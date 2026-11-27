using UnityEngine;

public class thuoc_tinh_quai : MonoBehaviour
{
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public float health_bar = 100;
    public float speed = 1f;
    public float vitri_dichuyen = 0;
    public bool ischasing=false;
    public float target_point=0;
    public float vitri_hientai;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        vitri_hientai = transform.position.x;
    }
}
