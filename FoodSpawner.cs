using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public GameObject foodPrefab;
    public float spawnRate = 1.5f;
    public float xRange = 7.5f;

    void Start()
    {
        InvokeRepeating("SpawnFood", 1f, spawnRate);
    }

    void SpawnFood()
    {
        float randomX = Random.Range(-xRange, xRange);
        Vector3 spawnPos = new Vector3(randomX, 6f, 0);
        Instantiate(foodPrefab, spawnPos, Quaternion.identity);
    }
}