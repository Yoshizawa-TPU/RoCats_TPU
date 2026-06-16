using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class JoyConIntoTwoHalves : MonoBehaviour
{
    public RectTransform leftHeart;
    public RectTransform rightHeart;

    public float moveDistance = 200f; // 離れる距離(px)
    public float duration = 1f;       // アニメーション時間(秒)

    private Vector2 leftStartPos;
    private Vector2 rightStartPos;
    private Quaternion leftStartRot;
    private Quaternion rightStartRot;

    private float timer = 0f;
    private bool isSplitting = false;

    public string sceneName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftStartPos = leftHeart.anchoredPosition;
        rightStartPos = rightHeart.anchoredPosition;
        leftStartRot = leftHeart.localRotation;
        rightStartRot = rightHeart.localRotation;

        StartCoroutine("Spllits");
    }

    // Update is called once per frame
    void Update()
    {
        if (isSplitting)
        {
            Debug.Log("作動中");
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / duration);

            // Lerpで徐々に左右に動かす
            leftHeart.anchoredPosition = Vector2.Lerp(
                leftStartPos,
                leftStartPos + Vector2.left * moveDistance,
                t
            );

            rightHeart.anchoredPosition = Vector2.Lerp(
                rightStartPos,
                rightStartPos + Vector2.right * moveDistance,
                t
            );

            leftHeart.localRotation = Quaternion.Lerp(
               leftStartRot,
               Quaternion.Euler(0, 0, 45),
               t
           );

            rightHeart.localRotation = Quaternion.Lerp(
                rightStartRot,
                Quaternion.Euler(0, 0, -45),
                t
            );
        }

    }

    public void StartSplit()
    {
        isSplitting = true;
        timer = 0f;
    }

    IEnumerator Spllits()
    {
        FadeManager.Instance.FadeIn(2f);
        yield return new WaitForSeconds(1.5f);
        StartSplit();
        yield return new WaitForSeconds(3.0f);
        FadeManager.Instance.FadeOut(2f);
        yield return new WaitForSeconds(3.0f);
        SceneLoader.Instance.LoadScene(UIManager.sceneToLoad);
    }
}
