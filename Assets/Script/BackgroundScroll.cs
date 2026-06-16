using UnityEngine;
using UnityEngine.UI;

public class BackgroundScroll : MonoBehaviour
{
    //“®‚­‘¬‚³
    public float scrollSpeed = 0.1f;
    private RawImage rawImage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rawImage = GetComponent<RawImage>();
    }

    // Update is called once per frame
    void Update()
    {
        Rect rect = rawImage.uvRect;
        rect.y += scrollSpeed * Time.deltaTime;
        rawImage.uvRect = rect;
    }
}
