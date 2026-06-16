using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Timer : MonoBehaviour
{
    [Header("タイマーの秒数")]
    public float maxTime = 30f;

    [Header("UIスライダー")]
    public Slider timerSlider;
    public TMP_Text timerText;

    private bool littletime = false;
    private float currentTime;

    private Video video;
    static public bool GameCler = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timerText.color = Color.black;
        //maxTime =GameSettings.PlayTime;
        currentTime = maxTime;
        timerSlider.maxValue = maxTime;
        timerSlider.value = maxTime;
        UpdateTimerText();
        video = FindObjectOfType<Video>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!Stage3.IsGameStarted) return;

        currentTime -= Time.deltaTime;
        currentTime = Mathf.Clamp(currentTime, 0f, maxTime);

        timerSlider.value = currentTime;
        UpdateTimerText();

        if(currentTime <=61f)
        {
            if (!littletime)
            {
                littletime = true;
                Debug.Log("残り１Min");
                timerText.color = Color.red;
            }
        }
        if (currentTime <= 0f)
        {
           if(!GameCler)
            {
                TimeOver();
            }
        }
    }
    private void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    private void TimeOver()
    {
        Debug.Log("Time Up!");
        //LoadingUI.Instance.LoadSceneBth("ResultScenes");
        // ここにゲーム終了などの処理を書く
        video.StartCoroutine(video.BadEndingVideos());
    }
}
