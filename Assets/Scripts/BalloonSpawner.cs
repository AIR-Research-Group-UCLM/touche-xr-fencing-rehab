using UnityEngine;
using System.Collections;

public class BalloonSpawner : MonoBehaviour
{
    [Header("Spawning Configuration")]
    public GameObject balloonPrefab;
    public float timeBetweenSpawns = 2f;
    [Tooltip("Lateral dispersion (meters) around the gaze direction")]
    public float rangeX = 0.8f;

    [Header("Distance from subject (calibration)")]
    [Tooltip("The player's head (CenterEyeAnchor). Auto-found if empty.")]
    public Transform head;
    [Tooltip("Fraction of the tip reach at which balloons appear")]
    [Range(0.3f, 1.1f)] public float distancePercent = 0.66f;
    [Tooltip("Use reach from the calibration profile. If false, uses fallbackDistance.")]
    public bool useProfileReach = true;
    [Tooltip("Fixed distance (meters) if the profile is not available")]
    public float fallbackDistance = 1.25f;
    [Tooltip("Height (world Y) from which the balloon starts")]
    public float spawnGroundY = 0f;

    [Header("State (read-only)")]
    public float currentSpawnDistance = 1.25f;

    private bool isSpawning = false;
    private float tipReach = -1f;

    private Vector3 referenceHeadPosition;
    private Vector3 referenceHeadForward;

    void Start()
    {
        if (head == null)
        {
            GameObject g = GameObject.Find("CenterEyeAnchor");
            if (g != null) head = g.transform;
            else if (Camera.main != null) head = Camera.main.transform;
        }

        LoadReach();
    }

    private void LoadReach()
    {
        tipReach = -1f;

        if (!useProfileReach) return;

        CalibrationProfile profile = CalibrationProfileStore.Load();
        if (profile == null)
        {
            Debug.LogWarning("[BalloonSpawner] No calibration profile: using fixed distance " + fallbackDistance);
            return;
        }

        var fwd = profile.Get(FencingDirection.ForwardCentral);
        if (fwd != null && fwd.tipReachMagnitude > 0f)
        {
            tipReach = fwd.tipReachMagnitude;
            Debug.Log("[BalloonSpawner] Tip reach from profile: " + tipReach.ToString("F3") +
                      " m  (subject: " + profile.subjectId + ")");
        }
        else
        {
            Debug.LogWarning("[BalloonSpawner] Profile without valid reach: using fixed distance " + fallbackDistance);
        }
    }

    public void StartSpawning()
    {
        ApplyDifficultySettings();
        if (!isSpawning)
        {
            if (head != null)
            {
                referenceHeadPosition = head.position;
                referenceHeadForward = head.forward;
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
                rangeX = 0.4f;
                distancePercent = 0.5f;
                break;
            case DifficultyLevel.Medium:
                timeBetweenSpawns = 2f;
                rangeX = 0.8f;
                distancePercent = 0.66f;
                break;
            case DifficultyLevel.High:
                timeBetweenSpawns = 1f;
                rangeX = 1.2f;
                distancePercent = 0.85f;
                break;
        }
        Debug.Log($"[BalloonSpawner] Applied {DifficultyManager.instance.currentDifficulty} difficulty: {timeBetweenSpawns}s spawn rate, {rangeX}m range, {distancePercent} distance multiplier");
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
            Vector3 spawnPosition = ComputeSpawnPosition();

            if (balloonPrefab != null)
            {
                GameObject newObject = Instantiate(balloonPrefab, spawnPosition, balloonPrefab.transform.rotation);
                newObject.GetComponent<FloatingBalloon>().direction = Vector3.up;

                if (BalloonMetricsTracker.instance != null)
                {
                    BalloonMetricsTracker.instance.OnBalloonSpawned();
                }
            }
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }

    private Vector3 ComputeSpawnPosition()
    {
        float dist = (tipReach > 0f) ? distancePercent * tipReach : fallbackDistance;
        currentSpawnDistance = dist;

        if (head == null)
        {
            return new Vector3(transform.position.x + Random.Range(-rangeX, rangeX), spawnGroundY, dist);
        }
        Vector3 fwd = referenceHeadForward;
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 1e-6f) fwd = Vector3.forward;
        fwd.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized * -1f;
        Vector3 origin = new Vector3(referenceHeadPosition.x, spawnGroundY, referenceHeadPosition.z);
        float lateral = Random.Range(-rangeX, rangeX);

        return origin + fwd * dist + right * lateral;
    }
}