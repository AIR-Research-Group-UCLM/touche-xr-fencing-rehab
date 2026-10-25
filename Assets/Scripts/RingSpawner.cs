using UnityEngine;
using System.Collections;

public class RingSpawner : MonoBehaviour
{
    [Header("Spawning Configuration")]
    public GameObject ringPrefab;
    public float timeBetweenSpawns = 2f;
    
    [Header("Calibration Settings")]
    [Tooltip("The player's head (CenterEyeAnchor). Auto-found if empty.")]
    public Transform head;
    [Tooltip("Use reach from the calibration profile. If false, uses fallbackRangeX.")]
    public bool useProfileReach = true;
    [Tooltip("Fixed range X (meters) if the profile is not available")]
    public float fallbackRangeX = 0.8f;
    [Tooltip("Fixed range Y (meters) if the profile is not available")]
    public float fallbackRangeY = 0.4f;
    [Tooltip("Fraction of the lateral reach at which rings appear (controlled by difficulty)")]
    [Range(0.1f, 1.0f)] public float reachPercent = 0.8f;
    [Tooltip("How far forward the rings spawn")]
    public float spawnDistanceZ = 5f;
    [Tooltip("Base height at which the rings spawn if head is not found")]
    public float spawnHeightY = 1.2f;

    [Header("State (read-only)")]
    public float currentMinX = -0.8f;
    public float currentMaxX = 0.8f;
    public float currentMinY = -0.4f;
    public float currentMaxY = 0.4f;

    private bool isSpawning = false;
    private float currentRingSpeed = 1.5f;
    private Vector3 spawnOrigin;

    void Start()
    {
        if (head == null)
        {
            GameObject g = GameObject.Find("CenterEyeAnchor");
            if (g != null) head = g.transform;
            else if (Camera.main != null) head = Camera.main.transform;
        }

        spawnOrigin = (head != null) 
            ? head.position 
            : new Vector3(transform.position.x, spawnHeightY, transform.position.z);

        LoadReach();
    }

    private void LoadReach()
    {
        currentMinX = -fallbackRangeX;
        currentMaxX = fallbackRangeX;
        currentMinY = -fallbackRangeY;
        currentMaxY = fallbackRangeY;

        if (!useProfileReach) return;

        CalibrationProfile profile = CalibrationProfileStore.Load();
        if (profile == null)
        {
            Debug.LogWarning("[RingSpawner] No calibration profile: using fallbackRangeX " + fallbackRangeX);
            return;
        }

        // We check the 4 corners to find the maximum lateral reach for this subject.
        FencingDirection[] corners = { 
            FencingDirection.HighInside, 
            FencingDirection.HighOutside, 
            FencingDirection.LowInside, 
            FencingDirection.LowOutside 
        };

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;
        bool foundValid = false;

        foreach (var dir in corners)
        {
            var measurement = profile.Get(dir);
            if (measurement != null && measurement.repetitionCount > 0)
            {
                float x = measurement.tipReachMedianLocal.x;
                float y = measurement.tipReachMedianLocal.y;
                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
                foundValid = true;
            }
        }

        if (foundValid)
        {
            currentMinX = Mathf.Min(0, minX); 
            currentMaxX = Mathf.Max(0, maxX);
            currentMinY = Mathf.Min(0, minY);
            currentMaxY = Mathf.Max(0, maxY);
            Debug.Log($"[RingSpawner] Reach from profile: X[{currentMinX:F3}, {currentMaxX:F3}], Y[{currentMinY:F3}, {currentMaxY:F3}] (subject: {profile.subjectId})");
        }
        else
        {
            Debug.LogWarning("[RingSpawner] Profile without valid corner reach: using fallbackRangeX " + fallbackRangeX);
        }
    }

    public void StartSpawning()
    {
        ApplyDifficultySettings();
        if (!isSpawning)
        {
            if (head != null)
            {
                spawnOrigin = head.position;
            }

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
                timeBetweenSpawns = 3f;
                reachPercent = 0.4f;
                currentRingSpeed = 1.0f;
                break;
            case DifficultyLevel.Medium:
                timeBetweenSpawns = 2f;
                reachPercent = 0.7f;
                currentRingSpeed = 1.5f;
                break;
            case DifficultyLevel.High:
                timeBetweenSpawns = 1f;
                reachPercent = 0.9f;
                currentRingSpeed = 2.5f;
                break;
        }
        Debug.Log($"[RingSpawner] Applied {DifficultyManager.instance.currentDifficulty} difficulty: {timeBetweenSpawns}s spawn rate, {reachPercent * 100}% reach range, {currentRingSpeed} speed");
    }

    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
    }

    private IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            Vector3 spawnPosition = ComputeSpawnPosition(out Vector3 forwardDir);
            
            if (ringPrefab != null)
            {
                GameObject newObject = Instantiate(ringPrefab, spawnPosition, ringPrefab.transform.rotation);                
                FloatingBalloon fb = newObject.GetComponent<FloatingBalloon>();
                if (fb != null)
                {
                    fb.direction = -forwardDir;
                    fb.speed = currentRingSpeed;
                }

                if (RingMetricsTracker.instance != null)
                {
                    RingMetricsTracker.instance.OnRingSpawned();
                }
            }

            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }

    private Vector3 ComputeSpawnPosition(out Vector3 forwardDir)
    {
        // Calculate lateral offset using their calibrated bounds and current difficulty
        float minBoundX = currentMinX * reachPercent;
        float maxBoundX = currentMaxX * reachPercent;
        float randomX = Random.Range(minBoundX, maxBoundX);

        float minBoundY = currentMinY * reachPercent;
        float maxBoundY = currentMaxY * reachPercent;
        float randomY = Random.Range(minBoundY, maxBoundY);

        forwardDir = Vector3.forward;
        Vector3 rightDir = Vector3.right;

        return spawnOrigin + forwardDir * spawnDistanceZ + rightDir * randomX + Vector3.up * randomY;
    }
}
