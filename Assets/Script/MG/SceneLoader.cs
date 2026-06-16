//using Unity.VisualScripting.Dependencies.Sqlite;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;
    private Coroutine currentCoroutine;

    bool isLoading;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }

    void Start()
    {
        isLoading = false;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            // 現在のアクティブなシーンを取得
            Scene currentScene = SceneManager.GetActiveScene();
            // シーンを再読み込み
            SceneManager.LoadScene(currentScene.name);
        }
    }

    public void LoadScene(string sceneName)
    {
        if (isLoading) return;//連打防止

        isLoading = true;

        StartCoroutine(LoadSceneAsync(sceneName));
    }

    private System.Collections.IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }

}
