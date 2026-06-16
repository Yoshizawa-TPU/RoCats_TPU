using UnityEngine;

public class BounceWall : MonoBehaviour
{
    public float bounceForce = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter(Collision collision)
    {
        // 自機にだけ反応する（タグで判定）
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("壁にあたった");
            Rigidbody rb = collision.rigidbody;
            if (rb != null)
            {
                Vector3 normal = collision.contacts[0].normal;

                Vector3 forceDirection = new Vector3(normal.x, 0f, 0f).normalized;

                Vector3 currentVelocity = rb.linearVelocity;
                rb.linearVelocity = new Vector3(0f, currentVelocity.y, currentVelocity.z);

                // X方向にだけ反発力を加える
                rb.AddForce(forceDirection * bounceForce, ForceMode.Impulse);
            }
        }
    }
}
