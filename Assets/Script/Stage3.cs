using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Stage3 : MonoBehaviour
{
    [SerializeField] private RawImage rawImage;
    [SerializeField] private Texture[] countdownTextures;
    [SerializeField] private float interval = 1f;
    [SerializeField] private RawImage image;


    public static bool IsGameStarted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsGameStarted = false;
        //StartCoroutine(Stage3Fade());
        Debug.Log("フェード開始");
        FadeManager.Instance.FadeIn(2f);
        Debug.Log("フェード終了");
        StartCoroutine(countDown());
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(Time.timeScale);


    }

    private IEnumerator countDown()
    {
        image.enabled = true;
        yield return new WaitForSeconds(interval);
        image.enabled = false;
        for (int i = 0; i < countdownTextures.Length; i++)
        {
            SoundManager.Instance.PlaySFX("Pi");
            rawImage.texture = countdownTextures[i];
            rawImage.enabled = true;

            yield return new WaitForSeconds(interval);
        }
        SoundManager.Instance.PlaySFX("Rocats_startSE");
        rawImage.enabled = false;
        IsGameStarted = true;

    }

    private IEnumerator Stage3Fade()
    {
        Debug.Log("コルーチン開始");
        //FadeManager.Instance.FadeIn(2f);
        yield return new WaitForSeconds(2.0f);
        Debug.Log("コルーチン終わり");

    }
}
