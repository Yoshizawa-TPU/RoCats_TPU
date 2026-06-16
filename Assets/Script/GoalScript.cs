using UnityEngine;

public class GoalScript : MonoBehaviour
{
    private Video video;
    private WhiteOut whiteOut;
    private bool Flag = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        video = FindObjectOfType<Video>();
        whiteOut = FindObjectOfType<WhiteOut>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Flag = true;
            if (Flag) { 
            Debug.Log("Ç≤Å[ÇÈ");
            Timer.GameCler = true;
            whiteOut.StartCoroutine(whiteOut.Expand());
            GameTimer.Instance.StopTimer();
            SoundManager.Instance.Ending();
            //video.StartCoroutine(video.EndingVideos());
            //LoadingUI.Instance.LoadSceneBth("ResultScenes");
        }
        }
    }
}
