using UnityEngine;

public class Window : MonoBehaviour
{

    public float highRate = 10f;
    public float lowTate = 5f;
    public GameObject player;
    public UI Discoverability;
    private GameObject DiscoverabilityObject;

    private BoxCollider triggerCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("rocats");
        if (player == null)
            Debug.Log("NotFoundRocats");

        DiscoverabilityObject = GameObject.Find("Discoverability");
        Discoverability = DiscoverabilityObject.GetComponent<UI>();
        if (DiscoverabilityObject == null)
            Debug.Log("NotFoundDiscoverability");
        

        triggerCollider = GetComponent<BoxCollider>();
        if(!triggerCollider.isTrigger)
        {
            triggerCollider.isTrigger = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        //Debug.Log("‚ ‚½‚Á‚½");
        if(other.transform.tag=="Player")
        {
            Debug.Log("B");

            Vector3 closestPoint = triggerCollider.ClosestPoint(player.transform.position);
            float distance = Vector3.Distance(player.transform.position, closestPoint);

            //Œõ‚Ì”½“]
            if(distance<0.2f)
            {
                DiscoveryGauge(highRate);
            }
            else
            {
                DiscoveryGauge(lowTate);
            }

            DiscoveryGauge(lowTate);
        }
    }
    void DiscoveryGauge(float amount)
    {
        Debug.Log("A");
        //”­Œ©‚³‚ê‚½‚Æ‚«‚Ìˆ—‚ð‚¢‚ê‚éB
        Discoverability.addGetect(amount*Time.deltaTime);
        //Debug.Log($"”­Œ©“+{amount}");
    }
}
