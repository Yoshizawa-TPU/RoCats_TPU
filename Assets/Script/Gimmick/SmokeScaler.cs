using UnityEngine;

public class SmokeScaler : MonoBehaviour
{
    [Header("操作するパーティクル")]
    public ParticleSystem smokeParticle; 

    [Header("成長・縮小設定")]
    public float growSpeed = 0.3f;      
    public float shrinkSpeed = 1.0f;   
    public float minPower = 0f;   
    public float maxPower = 1f;  

    [Header("パーティクル変化設定")]
    public float minSize = 0.5f; 
    public float maxSize = 2.0f; 
    public float minEmission = 5f;   
    public float maxEmission = 50f; 

    private ParticleSystem.MainModule main;
    private ParticleSystem.EmissionModule emission;
    private float power = 0f;

    void Start()
    {
        if (smokeParticle == null)
        {
            enabled = false;
            return;
        }

        main = smokeParticle.main;
        emission = smokeParticle.emission;
    }

    void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("InputSksy");
            power += growSpeed;
        }
       
        power -= Time.deltaTime * shrinkSpeed;
        power = Mathf.Clamp(power, minPower, maxPower);
      
        float size = Mathf.Lerp(minSize, maxSize, power);
        float rate = Mathf.Lerp(minEmission, maxEmission, power);

        main.startSize = size;
        emission.rateOverTime = rate;
    }
}
