using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class CatFood : MonoBehaviour
{
    [SerializeField] private float hoverHeight = 0.5f;   // è„â∫ÇÃêUïù
    [SerializeField] private float hoverSpeed = 2.0f;    // ë¨Ç≥
    private Vector3 startPos;
    private bool isPicked = false;
    public bool isBig = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;
        transform.position = startPos + new Vector3(0, yOffset, 0);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (isPicked) return;
        if (other.CompareTag("Player"))
        {
            isPicked = true;
            if (isBig)
            {
                SoundManager.Instance.PlaySFX("Catfood_big");
            }
            else
            {
                SoundManager.Instance.PlaySFX("Catfood_small");
            }
            Destroy(gameObject);
            //à»â∫Ç…èàóùÇèëÇ≠ÅB
        }
    }
}
