using UnityEngine;

public class FreezeRotate : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    public bool FreezeFlag = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject==enemy)
        FreezeFlag = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject==enemy)
        FreezeFlag = false;
    }
}
