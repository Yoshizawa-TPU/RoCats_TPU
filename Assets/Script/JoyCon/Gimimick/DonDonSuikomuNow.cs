using UnityEngine;

public class DonDonSuikomuNow : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] private float dndnPawer;//ãzÇ¢çûÇﬁóÕ

    private void Start()
    {
        player = GameObject.Find("rocats");
        if (player == null)
        {
            Debug.Log("ÇÎÇ´Ç·Ç¡Ç¬Ç™å©Ç¬Ç©ÇËÇ‹ÇπÇÒÇ≈ÇµÇΩ");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        Rigidbody rigidbody = other.gameObject.GetComponent<Rigidbody>();

        Vector3 vector3 = transform.position - other.gameObject.transform.position;
        vector3.Normalize();

        if (other.gameObject.tag == "Player")
        {

            rigidbody.linearVelocity *= 0.8f;

            rigidbody.AddForce(vector3 * rigidbody.mass * dndnPawer);
        }
        //else
        //{
        //    rigidbody.AddForce(-vector3 * rigidbody.mass * 80.0f);
        //}
    }
}
