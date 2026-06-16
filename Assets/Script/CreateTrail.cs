using UnityEngine;
using System.Collections;

public class CreateTrail : MonoBehaviour
{
    [SerializeField] private GameObject trailPrefab;
    [SerializeField] private GameObject trail;

    [SerializeField] private float Interval = 0.5f;
    [SerializeField] private float LifeTime = 1.5f;

    private Coroutine spawnCoroutine;
    void OnEnable()
    {
        spawnCoroutine = StartCoroutine(SpawnLoop());
    }

    void OnDisable()
    {
        if (spawnCoroutine != null)
            StopCoroutine(spawnCoroutine);
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnTrail();
            yield return new WaitForSeconds(Interval);
        }
    }

    private void SpawnTrail()
    {
        GameObject trail = Instantiate(
            trailPrefab,
            transform.position,
            transform.rotation
        );

        Destroy(trail, LifeTime);
    }
}
