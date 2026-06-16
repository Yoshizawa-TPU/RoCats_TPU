using UnityEngine;
using TMPro;


public class DebugText : MonoBehaviour
{
    [SerializeField] private SphereRocketController sphereRocketController;
    [SerializeField] private TextMeshProUGUI debugtext;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        debugtext.text =
            $"thrustForce : {sphereRocketController.thrustForce}\n" +   //â¡Ç¶ÇÈóÕ
            $"Angle : {sphereRocketController.Angle}\n"+                //êßå¿äpìx
            $"Gravity : {sphereRocketController.Gravity}\n"+            //èdóÕ
            $"AirResistance : {sphereRocketController.AirResistance}\n"+//ãÛãCíÔçR
            $"HighPow : {sphereRocketController.HighPow}\n"+            //ëÂÇ´Ç»óÕ
            $"Pow : {sphereRocketController.Pow}\n"+                    //óÕ
            $"HighPow : {sphereRocketController.LowPow}\n";             //è¨Ç≥Ç»óÕ

    }
}
