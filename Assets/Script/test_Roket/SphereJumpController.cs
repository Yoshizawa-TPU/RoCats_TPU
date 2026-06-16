using UnityEngine;

public class SphereRocketController : MonoBehaviour
{
    public GameObject player;
    public GameObject leftSphereObject;
    public GameObject rightSphereObject;
    private Rigidbody leftRb;
    private Rigidbody rightRb;

    [Header("設定用")]
    public float thrustForce = 20f;
    public float Angle = 45f;
    public float Gravity = -9.81f;
    public float AirResistance = 10f;
    public float HighPow = 1.5f;
    public float Pow = 1f;
    public float LowPow = 0.8f;

    bool inputCK = true;
    bool Release = false;
    bool flying = true;


    Vector3 dir = Vector3.up;
    [Space(10)]
    [SerializeField] ShakeManager_L leftSm;
    [SerializeField] ShakeManager_R rightSm;

    void Start()
    {
        Physics.gravity = new Vector3(0, Gravity, 0);
        leftRb = leftSphereObject.GetComponent<Rigidbody>();
        rightRb = rightSphereObject.GetComponent<Rigidbody>();
        leftRb.linearDamping = AirResistance;//空気抵抗
        rightRb.linearDamping = AirResistance;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY;

        if (leftRb == null || rightRb == null)
        {
            Debug.LogError("NOアタッチ");
        }
    }

    void FixedUpdate()
    {
        if (!Stage3.IsGameStarted) return;

        //LR同時に押されたとき
        if ((Input.GetMouseButton(0) && leftRb != null) && (Input.GetMouseButton(1) && rightRb != null)||
            (leftSm .powerOn_L &&leftRb !=null)&&(rightSm.powerOn_R &&rightRb!=null))
        {
            //Debug.Log("LR");
            if(flying)
            {
                Flying();
            }

            leftRb.AddForce(leftSphereObject.transform.up * (thrustForce* HighPow), ForceMode.Impulse);
            rightRb.AddForce(rightSphereObject.transform.up * (thrustForce* HighPow), ForceMode.Impulse);
            inputCK = false;
            rightRb.useGravity = false;
            leftRb.useGravity = false;

        }
        else
        {
            inputCK = true;
            //StopFlying();
           
        }
        // Lが押されたとき
        if ((Input.GetMouseButton(0) && leftRb != null)||(leftSm.powerOn_L && leftRb != null))
        {
            if (inputCK)
            {
                //Debug.Log("L");
                Start_flying();
                if (flying)
                {
                    Flying();
                }
                rightRb.useGravity = false;
                leftRb.useGravity = false;
                leftRb.AddForce(leftSphereObject.transform.up * (thrustForce * Pow), ForceMode.Impulse);
                rightRb.AddForce(rightSphereObject.transform.up * thrustForce* LowPow, ForceMode.Impulse);
            }
            
        }
        else if ((Input.GetMouseButton(1) && rightRb != null)||(rightSm.powerOn_R && rightRb != null))// Rが押されたとき
        {
            if (inputCK)
            {
                //Debug.Log("R");
                Start_flying();
                if (flying)
                {
                    Flying();
                }
                rightRb.useGravity = false;
                leftRb.useGravity = false;
                rightRb.AddForce(rightSphereObject.transform.up * (thrustForce * Pow), ForceMode.Impulse);
                leftRb.AddForce(leftSphereObject.transform.up * thrustForce * LowPow, ForceMode.Impulse);
            }
        }
        else
        {
            //Debug.Log("AnLR");
            StopFlying();
            //rightRb.AddForce(Vector3.down * (thrustForce* LowPow), ForceMode.Force);
            //leftRb.AddForce(Vector3.down * (thrustForce*LowPow), ForceMode.Force);
            //rightRb.linearVelocity = Vector3.zero;
            //leftRb.linearVelocity = Vector3.zero;
            //重力を使う
            Release = true;
            leftRb.useGravity = true;
            rightRb.useGravity = true;
        }

        // 自機のZ軸回転制限
        Vector3 euler = player.transform.localEulerAngles;

        // -180〜180度に変換
        if (euler.z > 180f)
        {
            euler.z -= 360f;
        }

        // ±45度にクランプ
        euler.z = Mathf.Clamp(euler.z, -Angle, Angle);

        // 角度を反映
        player.transform.localEulerAngles = euler;

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            BInput();
        }

        Physics.gravity = new Vector3(0, Gravity, 0);
    }

    public void BInput()
    {
        player.transform.position += Vector3.up * 0.5f;
        player.transform.eulerAngles = new Vector3(0, 0, 0);
    }

    public void Start_flying()
    {
        if(Release)
        {
            SoundManager.Instance.PlaySFX("flying_start");
            Release = false;
        }
       
    }

    public void Flying()
    {
        if(flying)
        {
            SoundManager.Instance.PlayLoopSE("flying");
            flying = false;
        }
    }
    public void StopFlying()
    {
        if (!flying)
        {
            SoundManager.Instance.StopLoopSE("flying");
            flying = true;
        }
    }
}
