using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialGoal : MonoBehaviour
{
    //[Header("ÉçÅ[ÉhâÊñ ")]
    //[SerializeField] private GameObject _loadingCanvasGO;
    //[SerializeField] private Slider _loadingSlider_1;
    //[SerializeField] private Slider _loadingSlider_2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //_loadingCanvasGO.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            //Debug.Log("Ç≤Å[ÇÈ");
            //GameTimer.Instance.StopTimer();
            //SceneLoader.Instance.LoadScene("StartScenes");
            //LoadSceneBth("StartScenes");
            LoadingUI.Instance.LoadSceneBth("StartScenes");
        }
    }
    //public void LoadSceneBth(string sceneToLoad)
    //{
    //    //_startMenuCanvasGO.SetActive(false);
    //    _loadingCanvasGO.SetActive(true);

    //    StartCoroutine(LoadSceneASync(sceneToLoad));
    //}
    //IEnumerator LoadSceneASync(string sceneToLoad)
    //{
    //    AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneToLoad);

    //    while (!loadOperation.isDone)
    //    {
    //        float progressValue = Mathf.Clamp01(loadOperation.progress / 0.9f);
    //        _loadingSlider_1.value = progressValue;
    //        _loadingSlider_2.value = progressValue;
    //        yield return null;
    //    }
    //}
}
