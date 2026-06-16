using UnityEngine;
using UnityEngine.Video;
using System.Collections;
using UnityEngine.UI;
using Unity.VisualScripting;

public class Video : MonoBehaviour
{
    [SerializeField] private VideoPlayer Ending;
    [SerializeField] private VideoPlayer EndingLoop;
    [SerializeField] private VideoPlayer BadEnd;
    [SerializeField] private VideoPlayer BadEndroop;
    [SerializeField] private RawImage EndingImage;
    [SerializeField] private RawImage EndingLoopImage;
    [SerializeField] private RawImage BadEndingImage;
    [SerializeField] private RawImage BadEndingLoopImage;

    private bool Key = false;


    public IEnumerator EndingVideos()
    {
        //ES‚Ì‰¹‚ªŽc‚Á‚Ä‚µ‚Ü‚¤
        //Time.timeScale = 0f;
        EndingImage.gameObject.SetActive(true);
        Ending.Play();
        yield return null;
    }
    public IEnumerator BadEndingVideos()
    {
        //ES‚Ì‰¹‚ªŽc‚Á‚Ä‚µ‚Ü‚¤
        //Time.timeScale = 0f;
        BadEndingImage.gameObject.SetActive(true);
        BadEnd.Play();
        yield return null;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Ending.loopPointReached += OnVideoEnd;
        BadEnd.loopPointReached += DabOnVideoEnd;
    }
    void OnVideoEnd(VideoPlayer vp)
    {
        EndingLoopImage.gameObject.SetActive(true);
        EndingLoop.Play();
        Key = true;
    }
    void DabOnVideoEnd(VideoPlayer vp)
    {
        BadEndingLoopImage.gameObject.SetActive(true);
        BadEndroop.Play();
        Key = true;
    }

        // Update is called once per frame
        void Update()
    {
        if (Key)
        {
            if(Input.anyKeyDown)
            {
                SceneLoader.Instance.LoadScene("StartScenes");
            }
        }

    }
}
