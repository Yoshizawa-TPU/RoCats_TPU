using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingUI : MonoBehaviour
{
    public static LoadingUI Instance;
    //[Header("メニュー画面")]
    //[SerializeField] private GameObject _startMenuButtons;
    //public  GameObject _startMenuCanvasGO;
    //[SerializeField] private GameObject _howToPlayCanvasGO;
    //[SerializeField] private GameObject _volumeSettingCanvasGO;
    [Header("ロード画面")]
    public GameObject _loadingCanvasGO;
    //public Slider _loadingSlider_1;
    //public Slider _loadingSlider_2;

    [Header("回転アイコン")]
    public RawImage _loadingSpinner;
    public float _rotateSpeed = 180f;

    bool isLoading;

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
        OpenStartMenu();
    }

    // Update is called once per frame
    void Update()
    {
        if (isLoading && _loadingSpinner != null)
        {
            _loadingSpinner.transform.Rotate(0f, 0f, -_rotateSpeed * Time.deltaTime);
        }
    }
    private void OpenStartMenu()
    {
        //_startMenuCanvasGO.SetActive(true);
        isLoading = false;
        _loadingCanvasGO.SetActive(false);
    }
    public void LoadSceneBth(string sceneToLoad)
    {
        if (isLoading) return;

        isLoading = true;

        Debug.Log("シーン切り替え");
        //_startMenuCanvasGO.SetActive(false);
        _loadingCanvasGO.SetActive(true);

        StartCoroutine(LoadSceneASync(sceneToLoad));
    }
    IEnumerator LoadSceneASync(string sceneToLoad)
    {
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneToLoad);

        while (!loadOperation.isDone)
        {
            float progressValue = Mathf.Clamp01(loadOperation.progress / 0.9f);
            //_loadingSlider_1.value = progressValue;
            //_loadingSlider_2.value = progressValue;
            yield return null;
        }
    }
}
