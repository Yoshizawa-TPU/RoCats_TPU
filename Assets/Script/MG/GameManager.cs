using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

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
        //Scene currentScene = SceneManager.GetActiveScene();
        //if (currentScene.name == "Stage_3")
        //{
        //    Debug.Log("ƒƒCƒ“‚É“Ë“ü");
        //    FadeManager.Instance.FadeIn(3f);
        //}
    }

    public void StageScene()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
