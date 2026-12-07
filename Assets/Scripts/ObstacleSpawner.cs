using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("References")] 
    public Store store;
    public GameObject[] spawnableObstacles;
    public Transform spawnPoint;
    public GameObject beatLinePrefab;

    [Header("Customizable Lane Positions")]
    [Tooltip("X offsets relative to the SpawnPoint")]
    public float[] lanePositions = { -2f, 0f, 2f };

    [Header("Spawn Settings")]
    public bool randomizeLane = true;

    // Call this from your beat detection script
    private void OnEnable()
    {
        Store.SpawnCars += OnSpawnCars;
        Store.validActiveBeatEvent += OnValidBeatEvent;
    }

    private void OnDisable()
    {
        Store.SpawnCars -= OnSpawnCars;
        Store.validActiveBeatEvent -= OnValidBeatEvent;
    }

    public void OnSpawnCars(int[] carArray)
    {
        if (carArray[0] == 1) {SpawnEnemyAtLane(0);}
        if (carArray[1] == 1) {SpawnEnemyAtLane(1);}
        if (carArray[2] == 1) {SpawnEnemyAtLane(2);}
    }

    public void OnValidBeatEvent()
    {
        Vector3 spawnPosition = spawnPoint.position;

        spawnPosition.x += lanePositions[1];

        Instantiate(
            beatLinePrefab,
            spawnPosition,
            spawnPoint.rotation
        );
    }
    
    public void SpawnEnemy()
    {
        if (spawnPoint == null)
        {
            Debug.LogWarning("SpawnPoint is missing!");
            return;
        }

        if (lanePositions == null || lanePositions.Length == 0)
        {
            Debug.LogWarning("No lane positions configured!");
            return;
        }

        int laneIndex = Random.Range(0, lanePositions.Length);

        SpawnEnemyAtLane(laneIndex);
    }

    // Spawn at a specific lane if needed
    public void SpawnEnemyAtLane(int laneIndex)
    {
        if (spawnableObstacles == null || spawnableObstacles.Length == 0)
        {
            Debug.LogWarning("No spawnable obstacles configured!");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning("SpawnPoint is missing!");
            return;
        }

        if (lanePositions == null ||
            laneIndex < 0 ||
            laneIndex >= lanePositions.Length)
        {
            Debug.LogWarning("Invalid lane index!");
            return;
        }

        GameObject obstaclePrefab = spawnableObstacles[Random.Range(0, spawnableObstacles.Length)];
        if (obstaclePrefab == null)
        {
            Debug.LogWarning("The selected obstacle prefab is missing!");
            return;
        }

        Vector3 spawnPosition = spawnPoint.position;

        spawnPosition.x += lanePositions[laneIndex];

        Instantiate(
            obstaclePrefab,
            spawnPosition,
            spawnPoint.rotation
        );
    }

    // Test spawning directly from the Inspector
    [ContextMenu("Test Spawn Enemy")]
    private void TestSpawnEnemy()
    {
        SpawnEnemy();
    }
}
