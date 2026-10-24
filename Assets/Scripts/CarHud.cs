using TMPro;
using UnityEngine;

public class CarHud : MonoBehaviour
{
    public TextMeshProUGUI KmT;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public void updateHud(float km)
    {
        KmT.text = km.ToString("F0");
    }
}
