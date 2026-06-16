using UnityEngine;

public class AnGimmicks : MonoBehaviour
{
    [SerializeField] private GameObject[] Gimmic;
    public bool Check = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Check)
        {
            for (int i = 0; i < Gimmic.Length; i++)
            {
                Gimmic[i].SetActive(false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
