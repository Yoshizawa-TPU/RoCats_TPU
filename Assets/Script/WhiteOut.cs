using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class WhiteOut : MonoBehaviour
{
    [SerializeField] private Video video;
    [SerializeField] private RectTransform whitePanel;
    [SerializeField] private float duration = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartCoroutine(Expand());
    }

    public IEnumerator Expand()
    {
        SoundManager.Instance.PlaySFX("LoadingSE");
        float t = 0f;
        Vector3 startScale = Vector3.zero;
        Vector3 endScale = Vector3.one;

        while (t < duration)
        {
            t += Time.deltaTime;
            float rate = t / duration;
            whitePanel.localScale = Vector3.Lerp(startScale, endScale, rate);
            yield return null;
        }

        whitePanel.localScale = endScale;
        //whitePanel.localScale = new Vector3(0, 0, 1);
        video.StartCoroutine(video.EndingVideos());
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
