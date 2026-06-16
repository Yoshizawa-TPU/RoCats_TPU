using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseUI;
    public bool isPause = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Resume();
    }

    // Update is called once per frame
    void Update()
    {

        //Debug.Log(Time.timeScale);
        if (Input.GetKeyDown(KeyCode.P))
        {
            PauseInput();
        }
    }

    public void PauseInput()
    {
        if (isPause)
        {
            Resume();
        }
        else Pause();
    }

    public void Resume()
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1f;
        isPause = false;
    }

    public void Pause()
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0f;
        isPause = true;
    }
}
