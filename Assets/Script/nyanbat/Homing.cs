using UnityEngine;

//索敵・追跡するスクリプト
//索敵範囲のオブジェクトにアタッチ
public class Homing : MonoBehaviour
{
    // プレイヤーのTransformを参照するための変数
    private Transform player;
    public Transform returnPoint;
    public GameObject police;

    [SerializeField] NyanBatPolice isTouch;
    [SerializeField] FreezeRotate isFreeze;

    // オブジェクトの移動速度
    [Header("追いかける速さ")]
    public float speed = 0.1f;

    bool returnFlag;   //true:戻る   false:戻らない

    private Quaternion initialRotation;

    private void Start()
    {
        player = isTouch.player.transform;
        returnFlag = true;
        initialRotation = police.transform.rotation;
    }

    private void Update()
    {
        if (returnFlag)
        {
           
            if (!isFreeze.FreezeFlag)
            {
                police.transform.LookAt(returnPoint);
                police.transform.Translate(0, 0, speed);
            }
            else 
            {
                //police.transform.LookAt(new Vector3(0,0,0));
                police.transform.rotation = initialRotation;
                //police.transform.Translate(0, 0, 0);
            }

        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            police.transform.LookAt(player);
            police.transform.Translate(0, 0, speed);

            returnFlag = false;
            if (isTouch.touchFlag)
            {
                Destroy(this.gameObject);
            }
        }

    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            returnFlag = true;
        }
    }
}
