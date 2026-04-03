// PowerUpSpawner.cs
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject speedBoostPrefab;
    public GameObject invisibilityPrefab;

    [Header("Настройки спавна")]
    public Transform[] spawnPoints; // задаёшь в инспекторе
    public float spawnInterval = 10f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnRandom), 2f, spawnInterval);
    }

    private void SpawnRandom()
    {
        if (spawnPoints.Length == 0) return;

        GameObject[] prefabs = { speedBoostPrefab, invisibilityPrefab };
        
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Instantiate(prefab, point.position, Quaternion.identity);
    }
}