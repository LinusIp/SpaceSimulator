using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class asteeroids : MonoBehaviour
{
    // Drag your 8 asteroid prefabs into this array in the Inspector
    [SerializeField] private GameObject[] asteroidPrefabs;

    // How many asteroids you want to spawn total
    [SerializeField] private int numberOfAsteroids = 8;

    // Define the boundaries of the spawning box area around the spawner
    [SerializeField] private Vector3 spawnRange = new Vector3(100000f, 100f, 100000000000000f);

    void Start()
    {
        SpawnAsteroids();
    }

    void SpawnAsteroids()
    {
        // Safety check to make sure you actually assigned prefabs
        if (asteroidPrefabs == null || asteroidPrefabs.Length == 0)
        {
            Debug.LogError("Please assign asteroid prefabs to the Spawner script!");
            return;
        }

        for (int i = 0; i < 3000; i++)
        {
            // 1. Pick a random asteroid from your array of 8
            int randomIndex = Random.Range(0, asteroidPrefabs.Length);
            GameObject selectedAsteroid = asteroidPrefabs[randomIndex];

            // 2. Generate a random position within your defined range
            Vector3 randomPosition = new Vector3(
                Random.Range(-spawnRange.x / 2, spawnRange.x / 2),
                Random.Range(-spawnRange.y / 2, spawnRange.y / 2),
                Random.Range(-spawnRange.z / 2, spawnRange.z / 2)
            );

            // Offset by the spawner's actual position so you can move the box around in Unity
            Vector3 finalSpawnPosition = transform.position + randomPosition;

            // 3. Give it a random rotation so they don't all look identical
            Quaternion randomRotation = Quaternion.Euler(
                Random.Range(0f, 360f),
                Random.Range(0f, 360f),
                Random.Range(0f, 360f)
            );

            // 4. Instantiate the asteroid into the scene
            Instantiate(selectedAsteroid, finalSpawnPosition, randomRotation);
        }
    }

    // This lets you visually see the spawn box zone in your Scene View!
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, spawnRange);
    }
}
