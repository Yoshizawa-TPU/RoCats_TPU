using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    //フェードイン・フェードアウトをどこからでも行えるよう

    public static FadeManager Instance;
    public RawImage fadeImage;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (fadeImage == null)
            {
                fadeImage = GetComponentInChildren<RawImage>(true);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void FadeIn(float duration = 1f)
    {
        if (fadeImage == null) return;

        // 無効なら有効化してから開始
        if (!fadeImage.gameObject.activeSelf)
        {
            fadeImage.gameObject.SetActive(true);
        }

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(Fade(1f, 0f, duration));
    }

    public void FadeOut(float duration = 1f)
    {
        if (fadeImage == null) return;

        // 無効なら有効化してから開始
        if (!fadeImage.gameObject.activeSelf)
        {
            fadeImage.gameObject.SetActive(true);
        }

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(Fade(0f, 1f, duration));
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float time = 0f;
        Color color = fadeImage.color;

        while (time < duration)
        {
            float t = time / duration;
            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = color;
            time += Time.deltaTime;
            yield return null;
        }

        // 最終値を補正
        color.a = endAlpha;
        fadeImage.color = color;

        // 完全に透明になったら非表示にしても良い
        if (endAlpha == 0f)
        {
            fadeImage.gameObject.SetActive(false);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
