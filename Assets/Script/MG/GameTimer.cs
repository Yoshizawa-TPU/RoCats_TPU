using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance;
    private float startTime;
    private float clearTime;
    private bool isTiming = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartTimer();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("タイマー" + clearTime);
        clearTime = Time.time - startTime;
    }
    public void StartTimer()
    {
        startTime = Time.time;
        isTiming = true;
    }

    public void StopTimer()
    {
        isTiming = false;
    }

    public float GetClearTime()
    {
        return clearTime;
    }
}
