using UnityEngine;
using System.Collections;

public class GoalEf : MonoBehaviour
{
    [Header("Shake Settings")]
    [SerializeField] float shakeDuration = 0.8f;
    [SerializeField] float shakePower = 0.2f;
    [SerializeField] float shakeSpeed = 40f;

    [Header("Launch Settings")]
    [SerializeField] float launchSpeed = 25f;
    [SerializeField] float acceleration = 40f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
        Launch();
    }

    public void Launch()
    {
        StartCoroutine(LaunchCoroutine());
    }

    IEnumerator LaunchCoroutine()
    {
        float timer = 0f;

        while (timer < shakeDuration)
        {
            float x = Mathf.Sin(Time.time * shakeSpeed) * shakePower;
            transform.position = startPos + new Vector3(x, 0f, 0f);

            timer += Time.deltaTime;
            yield return null;
        }

        transform.position = startPos;

        float speed = 0f;
        while (true)
        {
            speed += acceleration * Time.deltaTime;
            transform.Translate(Vector3.up * speed * Time.deltaTime);
            yield return null;
        }
    }
}
