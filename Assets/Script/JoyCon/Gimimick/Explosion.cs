using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private Value value;
    [SerializeField] private ParticleSystem explotionEffect;
    [SerializeField] private GameObject petL;
    [SerializeField] private GameObject petR;
    [SerializeField, Header("半径○ｍの範囲のBox,Enemyを破壊")]
    private float explosionRadius;

    Rigidbody rb;
    [SerializeField,Header("爆発したときにどのくらい飛ぶか")]
    private float thrustForce = 20f;

    private float countTime;
    public float resetTime;
    public static bool isExplode;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody>();
        isExplode = false;
        countTime = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (value.LRGaugeFlag||Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("爆発！！");
            
            Explode();
        }
        if (isExplode)
        {
            countTime += Time.deltaTime;
            if (countTime >= resetTime)
            {
                isExplode = false;
                countTime = 0f;
            }
        }
    }
    void Explode()
    {
        if (!isExplode)
        {
            SoundManager.Instance.PlaySFX("ExplosionCat");

            //回転リセット
            Vector3 rot = transform.eulerAngles;
            this.transform.eulerAngles = new Vector3(0,rot.y, 0);
            //ちょっと真上に飛ぶ
            rb.AddForce(this.gameObject.transform.up * (thrustForce * 1.5f), ForceMode.Impulse);
            isExplode = true;

            ParticleSystem newParticle1 = Instantiate(explotionEffect);
            // パーティクルの発生場所をこのスクリプトをアタッチしているGameObjectの場所にする。
            newParticle1.transform.position = petL.transform.position;
            // パーティクルを発生させる。
            newParticle1.Play();

            ParticleSystem newParticle2 = Instantiate(explotionEffect);
            // パーティクルの発生場所をこのスクリプトをアタッチしているGameObjectの場所にする。
            newParticle2.transform.position = petR.transform.position;
            // パーティクルを発生させる。
            newParticle2.Play();

           
        }  

        Collider[] colliders = Physics.OverlapSphere(this.transform.position, explosionRadius);

        foreach(Collider collider in colliders)
        {
            if (collider.tag == "Box"|| collider.tag == "Enemy")
            {
                Destroy(collider.gameObject);
            }
            //if (collider.tag == "Enemy")
            //{
            //    Destroy(collider.gameObject);
            //}
        }
       
    }
}
