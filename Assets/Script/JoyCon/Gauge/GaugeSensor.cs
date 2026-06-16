//using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class GaugeSensor : MonoBehaviour
{
    [SerializeField] GameObject BG_Image;
    [SerializeField] GameObject Fi_Image;

    private Color BG_Color;
    private Color Fi_Color;
    //private void Awake()
    //{
    //    BG_Color.a = 1.0f;
    //    BG_Color = BG_Image.GetComponent<Image>().color;
    //    Fi_Color.a = 1.0f;
    //    Fi_Color = Fi_Image.GetComponent<Image>().color;
    //}
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BG_Color = BG_Image.GetComponent<Image>().color;
        Fi_Color = Fi_Image.GetComponent<Image>().color;

        BG_Color.a = 1.0f;
        BG_Image.GetComponent<Image>().color = BG_Color;
        Fi_Color.a = 1.0f;
        Fi_Image.GetComponent<Image>().color = Fi_Color;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            BG_Color.a = 0.4f;
            BG_Image.GetComponent<Image>().color = BG_Color;
            Fi_Color.a = 0.7f;
            Fi_Image.GetComponent<Image>().color = Fi_Color;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            BG_Color.a = 1.0f;
            BG_Image.GetComponent<Image>().color = BG_Color;
            Fi_Color.a = 1.0f;
            Fi_Image.GetComponent<Image>().color = Fi_Color;
        }
    }
}
