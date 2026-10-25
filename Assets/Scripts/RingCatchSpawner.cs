using UnityEngine;
using System.Collections;

public class RingCatchSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject ringPrefab;
    public Transform playerHead;
    
    [Header("Physics Settings")]
    public float timeBetweenSpawns = 3f;
    public float spawnRangeX = 1.5f;
    public float forwardForce = 6f;
    public float upwardForce = 4f;

    [Header("Audio")]
    public AudioClip spawnSound;

    private bool isSpawning = false;

    public void StartSpawning()
    {
        ApplyDifficultySettings();
        if (!isSpawning)
        {
            isSpawning = true;
            StartCoroutine(SpawnRoutine());
        }
    }

    private void ApplyDifficultySettings()
    {
        if (DifficultyManager.instance == null) return;

        switch (DifficultyManager.instance.currentDifficulty)
        {
            case DifficultyLevel.Easy:
                timeBetweenSpawns = 4f;
                spawnRangeX = 0.5f;
                forwardForce = 5f;
                upwardForce = 5f;
                break;
            case DifficultyLevel.Medium:
                timeBetweenSpawns = 2.5f;
                spawnRangeX = 1.5f;
                forwardForce = 5f;
                upwardForce = 5f;
                break;
            case DifficultyLevel.High:
                timeBetweenSpawns = 1.5f;
                spawnRangeX = 2.5f;
                forwardForce = 5f;
                upwardForce = 5f;
                break;
        }
        Debug.Log($"[RingCatchSpawner] Applied {DifficultyManager.instance.currentDifficulty} difficulty: {timeBetweenSpawns}s spawn rate, {spawnRangeX}m range, {forwardForce}f/{upwardForce}u force");
    }

    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
    }

    IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            float randomX = Random.Range(-spawnRangeX, spawnRangeX);
            Vector3 spawnPosition = transform.position + new Vector3(randomX, 0, 0);

            if (spawnSound != null)
            {
                AudioSource.PlayClipAtPoint(spawnSound, spawnPosition);
            }

            GameObject newRing = Instantiate(ringPrefab, spawnPosition, Quaternion.identity);

            if (RingCatchMetricsTracker.instance != null)
            {
                RingCatchMetricsTracker.instance.OnRingSpawned();
            }

            Rigidbody ringRb = newRing.GetComponent<Rigidbody>();
            if (ringRb != null && playerHead != null)
            {
                Vector3 directionToPlayer = (playerHead.position - spawnPosition).normalized;
                
                Vector3 forceVector = (directionToPlayer * forwardForce) + (Vector3.up * upwardForce);
                
                ringRb.linearVelocity = forceVector;
            }

            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }
}