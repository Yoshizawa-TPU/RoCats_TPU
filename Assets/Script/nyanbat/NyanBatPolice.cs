using UnityEngine;

public class NyanBatPolice : MonoBehaviour
{
    //[SerializeField]
    public GameObject player;
    public bool touchFlag;
    public float policeRate = 5.0f;
    //private float countTime;
    //public float resetTime = 1.0f;

    private Rigidbody nyanbad_rb;

    //private GameObject DiscoverabilityObject;
    //private UI Discoverability;

    private void Start()
    {
        player = GameObject.Find("rocats");
        if (player == null)
        {
            Debug.Log("‚ë‚«‚á‚Á‚Â‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñ‚Å‚µ‚½");
        }
        //DiscoverabilityObject = GameObject.Find("Discoverability");
        //Discoverability = DiscoverabilityObject.GetComponent<UI>();
        //if (DiscoverabilityObject == null)
        //{
        //    Debug.Log("UI‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñ‚Å‚µ‚½");
        //}
        touchFlag = false;
        //countTime = 0.0f;
        nyanbad_rb = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        if (touchFlag)
        {
            DiscoveryGauge(policeRate);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag=="Player")
        {
            touchFlag = true;
            //this.gameObject.transform.parent = player.transform;
            FixedJoint FJ = gameObject.AddComponent<FixedJoint>();
            FJ.connectedBody = player.GetComponent<Rigidbody>();
            nyanbad_rb.useGravity = true;
            //Destroy(nyanbad_rb);

            //countTime += Time.deltaTime;
            //if (countTime <= resetTime)
            //{
            //   
            //    countTime = 0.0f;
            //}
           
        }
       
    }
    //private void OnCollisionExit(Collision collision)
    //{
    //    touchFlag = false;
    //}
    void DiscoveryGauge(float amount)
    {
        //Debug.Log("C");
        //”­Œ©‚³‚ê‚½‚Æ‚«‚Ìˆ—‚ð‚¢‚ê‚éB
        //Discoverability.addGetect(amount*Time.deltaTime);
        //Debug.Log($"”­Œ©“+{amount}");
    }
}
