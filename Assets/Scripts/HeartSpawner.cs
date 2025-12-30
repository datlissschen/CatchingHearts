using UnityEngine;

public class HeartSpawner : MonoBehaviour
{
    public GameObject heartPrefab; // We will slot the heart in here
    public float spawnRate = 1.0f;
    private float screenWidth;

    void Start()
    {
        screenWidth = Camera.main.aspect * Camera.main.orthographicSize;
        // Run the "SpawnHeart" function repeatedly
        InvokeRepeating("SpawnHeart", 1.0f, spawnRate);
    }

    void SpawnHeart()
    {
        // Pick a random position at the top of the screen
        float randomX = Random.Range(-screenWidth + 0.5f, screenWidth - 0.5f);
        Vector3 spawnPos = new Vector3(randomX, 6f, 0); // 6f is above the screen

        // Create the heart
        Instantiate(heartPrefab, spawnPos, Quaternion.identity);
    }
}