using UnityEngine;

public class GimmickSpawner : MonoBehaviour
{
    [SerializeField, Header("ê∂ê¨Ç≥ÇπÇÈÉMÉ~ÉbÉN")]
    private GameObject[] createGimmick;

    private GameObject randamGimmick;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int randomIndex = Random.Range(0, createGimmick.Length);
        randamGimmick = createGimmick[randomIndex];

        Instantiate(randamGimmick,this.gameObject.transform.position,randamGimmick.transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
