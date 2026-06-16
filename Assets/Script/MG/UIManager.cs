using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static string sceneToLoad;
    //アクティブUIの管理
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //[SerializeField] private SelectionScript Selection;
    void Start()
    {
        if (Time.timeScale == 0) Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
      
    }

    public void OnStartStage_3Button()
    {
        sceneToLoad = "Stage_3";
        StartCoroutine(OnStartButtonFade());
        //Debug.Log("フェード");
        //FadeManager.Instance.FadeOut(2f);
        //Debug.Log("画面移行");
        //SceneLoader.Instance.LoadScene("Stage_3");
    }
    public void OnStartStage_1Button()
    {
        sceneToLoad = "Stage_1";
        StartCoroutine(OnStartButtonFade());
        //Debug.Log("フェード");
        //FadeManager.Instance.FadeOut(2f);
        //Debug.Log("画面移行");
        //SceneLoader.Instance.LoadScene("Stage_3");
    }

    public void OnTitleButton()
    {
        SceneLoader.Instance.LoadScene("StartScenes");
    }

    public void OnResultButton()
    {
        SceneLoader.Instance.LoadScene("ResultScenes");
    }

    public void VolumeSettingButton()
    {
        SceneLoader.Instance.LoadScene("VolumeScenes");

    }


    public void OnEndButton()//ゲームプレイ終了用
    {
        

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
        

    }

    private IEnumerator OnStartButtonFade()
    {
        FadeManager.Instance.FadeOut(0.3f);
        yield return new WaitForSeconds(0.5f);
        SceneLoader.Instance.LoadScene("twoHalves");
    }

 
}
