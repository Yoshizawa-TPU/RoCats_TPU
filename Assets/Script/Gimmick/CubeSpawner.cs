using System.Collections.Generic;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    public GameObject cubePrefab;
    public BoxCollider spawnArea;
    public int spawnCount = 5;  // 元になるキューブの数
    public float minDistance = 1.0f;

    private List<Vector3> spawnedPositions = new List<Vector3>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int spawned = 0;
        int attempts = 0;
        int maxAttempts = 1000;

        while (spawned < spawnCount && attempts < maxAttempts)
        {
            Vector3 randomPos = GetRandomPositionInBox();

            if (IsPositionValid(randomPos))
            {
                SpawnCubeWithRandomNeighbors(randomPos);
                spawned++;
            }

            attempts++;
        }
    }
    Vector3 GetRandomPositionInBox()
    {
        Vector3 center = spawnArea.transform.position;
        Vector3 size = spawnArea.size;
        Vector3 scale = spawnArea.transform.localScale;

        Vector3 randomPos = center + new Vector3(
            Random.Range(-size.x * 0.5f * scale.x, size.x * 0.5f * scale.x),
            Random.Range(-size.y * 0.5f * scale.y, size.y * 0.5f * scale.y),
            0
        );

        return randomPos;
    }
    bool IsPositionValid(Vector3 newPos)
    {
        foreach (Vector3 pos in spawnedPositions)
        {
            if (Vector3.Distance(pos, newPos) < minDistance)
                return false;
        }
        return true;
    }
    void SpawnCubeWithRandomNeighbors(Vector3 centerPos)
    {
        Instantiate(cubePrefab, centerPos, Quaternion.identity);
        spawnedPositions.Add(centerPos);

        Vector3[] directions = new Vector3[]
        {
            Vector3.right,
            Vector3.left,
            Vector3.up,
            Vector3.down
        };

        for (int i = 0; i < 3; i++)  // 3回抽選（同じ方向も可）
        {
            Vector3 randomDir = directions[Random.Range(0, directions.Length)];
            Vector3 neighborPos = centerPos + randomDir;

            if (IsPositionValid(neighborPos))
            {
                Instantiate(cubePrefab, neighborPos, Quaternion.identity);
                spawnedPositions.Add(neighborPos);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
