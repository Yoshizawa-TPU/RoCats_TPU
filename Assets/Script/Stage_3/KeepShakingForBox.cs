using UnityEngine;

public class KeepShakingForBox : MonoBehaviour
{
    [SerializeField]private GameObject shakingCanvasGO;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //shakingCanvasGO = GameObject.Find("ShakingCanvas");
        //if (shakingCanvasGO == null)
        //{
        //    Debug.Log("UI‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñ‚Å‚µ‚½");
        //}
        shakingCanvasGO.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            shakingCanvasGO.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            shakingCanvasGO.SetActive(false);
        }
    }
    private void OnDestroy()
    {
        shakingCanvasGO.SetActive(false);
    }
}
