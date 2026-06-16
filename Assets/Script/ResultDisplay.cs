using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float clearTime = GameTimer.Instance.GetClearTime();
        timeText.text = $"Clear Time: {clearTime:F2}s";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
