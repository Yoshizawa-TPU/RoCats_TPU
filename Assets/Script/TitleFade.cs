using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class TitleFade : MonoBehaviour
{
    public GameObject Button;

    [Header("UI References")]
    public RawImage blackPanel;
    public RawImage titleLogo;

    [Header("Settings")]
    public float fadeDuration = 2f; // フェードにかける秒数

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(!blackPanel.gameObject.activeSelf)
        {
            blackPanel.gameObject.SetActive(true);
        }
        if (!blackPanel.enabled)
        {
            blackPanel.enabled = true;
        }
        Button.gameObject.SetActive(false);

        SetAlpha(blackPanel, 1f);
        SetAlpha(titleLogo, 0f);

        StartCoroutine(PlaySequence());
    }


    IEnumerator PlaySequence()
    {
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(FadeImage(blackPanel, 1f, 0f, fadeDuration));//黒パネルフェードアウト
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(FadeImage(titleLogo, 0f, 1f, fadeDuration));//ロゴフェードイン
        yield return new WaitForSeconds(0.5f);
        if(!Button.gameObject.activeSelf)
        {
            Button.gameObject.SetActive(true);
        }
    }

    IEnumerator FadeImage(RawImage img, float from, float to, float duration)
    {
        float time = 0f;
        while (time < duration)
        {
            float alpha = Mathf.Lerp(from, to, time / duration);
            SetAlpha(img, alpha);
            time += Time.deltaTime;
            yield return null;
        }
        SetAlpha(img, to); // 最終値をセット
    }

    public void SetAlpha(RawImage img, float alpha)
    {
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
