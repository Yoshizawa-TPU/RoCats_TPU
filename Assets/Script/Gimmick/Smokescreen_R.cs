using UnityEngine;

public class Smokescreen_R : MonoBehaviour
{
    public ParticleSystem Smoke;
    private ParticleSystem SmokeInstance;
    private Transform SmokeTransform;

    public float MaxSize = 2f;
    public float Speed = 1f;        // 縮むスピード
    public float GrowStep = 0.2f;   // 1回振るごとに増える大きさ

    private bool isSmoke = false;
    private bool isMax = false;      // 🔹 最大サイズに達したかどうか


    [SerializeField] private ShakeManager_R shakeManagerR;

    void Start()
    {
        SmokeInstance = Instantiate(Smoke, transform.position, Quaternion.identity, transform);
        SmokeTransform = SmokeInstance.transform;
        SmokeTransform.localScale = Vector3.zero;
        SmokeInstance.Stop();
    }

    void Update()
    {
        // 1回振るごとに大きくする
        if ((shakeManagerR != null && shakeManagerR.didShake) || Input.GetKeyDown(KeyCode.S))
        {
            Smokeing();
        }
        else
        {
            Smoked();
        }

        SmokeInstance.transform.position = transform.position;
    }

    public void Smokeing()
    {
        if (!isSmoke)
        {
            isSmoke = true;
            SmokeInstance.Play();
        }

        if (!isMax) // 🔹 最大サイズでなければ拡大
        {
            Vector3 newScale = SmokeTransform.localScale + Vector3.one * GrowStep;
            if (newScale.x >= MaxSize)
            {
                newScale = Vector3.one * MaxSize;
                isMax = true; // 🔹 最大サイズに到達したらフラグON
            }
            SmokeTransform.localScale = newScale;
        }
    }

    public void Smoked()
    {
        // 🔹 最大サイズなら維持（縮まない）
        if (isMax) return;

        if (isSmoke)
        {
            SmokeTransform.localScale -= Vector3.one * Speed * Time.deltaTime;
            if (SmokeTransform.localScale.x < 0f)
                SmokeTransform.localScale = Vector3.zero;

            if (SmokeTransform.localScale.x <= 0.05f)
            {
                isSmoke = false;
                SmokeInstance.Stop();
            }
        }
    }
}
