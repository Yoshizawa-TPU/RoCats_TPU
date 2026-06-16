using UnityEngine;

public class KeepShaking : MonoBehaviour
{
    [SerializeField]private GameObject shakingCanvasGO;
    //private bool shakingFlag;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //shakingCanvasGO = GameObject.Find("ShakingCanvas");
        //if (shakingCanvasGO == null)
        //{
        //    Debug.Log("UI‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñ‚Å‚µ‚½");
        //}
        shakingCanvasGO.SetActive(false);
        //shakingFlag = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Explosion.isExplode)
        {
            shakingCanvasGO.SetActive(false);
        }
    }
   
   
    private void OnCollisionEnter(Collision collision)
    {
        if (Stage3.IsGameStarted)
        {
            if (collision.gameObject.tag == "Player")
            {
                shakingCanvasGO.SetActive(true);
            }
        }
    }

    //private void OnDestroy()
    //{
    //    shakingCanvasGO.SetActive(false);
    //}
}
