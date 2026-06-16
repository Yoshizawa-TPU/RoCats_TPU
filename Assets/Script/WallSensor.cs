using UnityEngine;

public class WallSensor : MonoBehaviour
{
    private WallHitTrigger wallHit;

    void Start()
    {
        wallHit = GetComponentInParent<WallHitTrigger>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            Debug.Log($"{gameObject.name} ‚ª•Ç‚É“–‚½‚è‚Ü‚µ‚½");
            wallHit.HitWall();
        }
    }
}
