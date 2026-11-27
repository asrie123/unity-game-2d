using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class coinmanager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int demcoin=0;
    public TMPro.TextMeshProUGUI dem;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        dem.text = "Coin: " + demcoin.ToString();
    }
}
