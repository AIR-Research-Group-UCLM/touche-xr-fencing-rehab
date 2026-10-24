using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class GhostPlayer : MiniGameBase
{
    [Header("Testing")]

    [Header("Player References")]
    public Transform playerHead;
    
    [Header("Ghost References")]
    public GameObject ghostPrefab;

    [Header("Metrics")]
    public TrainingMetricsTracker tracker;

    public override IGameMetricsTracker MetricsTracker
    {
        get
        {
            if (tracker == null) tracker = GetComponent<TrainingMetricsTracker>();
            if (tracker == null) tracker = gameObject.AddComponent<TrainingMetricsTracker>();
            return tracker;
        }
    }

    void Awake()
    {
        if (tracker == null) tracker = GetComponent<TrainingMetricsTracker>();
        if (tracker == null) tracker = gameObject.AddComponent<TrainingMetricsTracker>();
        if (tracker != null && tracker.playerHead == null)
        {
            tracker.playerHead = playerHead;
        }
    }
    
    [Header("Ghost Visual Offsets")]
    public Vector3 headRotationOffset = Vector3.zero;

    private GameObject spawnedGhost;
    private Transform ghostHead;
    private Rigidbody ghostHandRb;
    private Quaternion initialHeadRotation = Quaternion.identity;

    private GhostRecording currentRecording;
    private bool isPlaying = false;
    private float playbackStartTime;
    
    public override void StartGame()
    {
        string dir = GhostRecorder.GetRecordingsDirectory();
        if (Directory.Exists(dir))
        {
            string[] files = Directory.GetFiles(dir, "*.json");
            if (files.Length > 0)
            {
                System.Array.Sort(files, (a, b) => File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a)));
                string latestFile = files[0];
                Debug.Log("Loading latest ghost record: " + latestFile);
                LoadAndPlay(latestFile);
                return;
            }
        }
        
        Debug.LogError("No ghost records found to play!");
        GameManager.instance.ReturnToMenu();
    }

    public override void StopGame()
    {
        StopPlayback();
    }

    public void LoadAndPlay(string path)
    {
        if (!File.Exists(path))
        {
            Debug.LogError("Ghost record not found at: " + path);
            GameManager.instance.ReturnToMenu();
            return;
        }

        string json = File.ReadAllText(path);
        currentRecording = JsonUtility.FromJson<GhostRecording>(json);

        if (currentRecording == null || currentRecording.frames.Count == 0)
        {
            Debug.LogError("Invalid or empty Ghost record.");
            GameManager.instance.ReturnToMenu();
            return;
        }

        SpawnGhost();
        
        isPlaying = true;
        playbackStartTime = Time.time;
        StartCoroutine(PlaybackRoutine());
        
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.SetScorePrefix("Hits recieved: ");
            ScoreManager.instance.ChangeState("FIGHT!", Color.red);
            ScoreManager.instance.ToggleStateDisplay(true);
            ScoreManager.instance.ToggleScoreDisplay(true);
        }
    }

    private void SpawnGhost()
    {
        Vector3 forwardXZ = new Vector3(playerHead.forward.x, 0, playerHead.forward.z).normalized;
        if (forwardXZ == Vector3.zero) forwardXZ = Vector3.forward;

        Vector3 spawnPos = new Vector3(playerHead.position.x, 0f, playerHead.position.z) + (forwardXZ * 1.3f);
        
        Vector3 directionToPlayer = (new Vector3(playerHead.position.x, 0, playerHead.position.z) - spawnPos).normalized;
        Quaternion spawnRot = Quaternion.LookRotation(directionToPlayer);

        spawnedGhost = Instantiate(ghostPrefab, spawnPos, spawnRot);
        
        ghostHead = spawnedGhost.transform.Find("GhostHead");
        if (ghostHead != null)
        {
            initialHeadRotation = ghostHead.localRotation;
        }
        ghostHandRb = spawnedGhost.transform.Find("GhostHand").GetComponent<Rigidbody>();
    }

    private void StopPlayback()
    {
        isPlaying = false;
        StopAllCoroutines();
        
        if (spawnedGhost != null)
        {
            Destroy(spawnedGhost);
        }
    }

    private IEnumerator PlaybackRoutine()
    {
        int currentIndex = 0;
        List<GhostFrame> frames = currentRecording.frames;

        while (isPlaying)
        {
            float currentTime = Time.time - playbackStartTime;

            while (currentIndex < frames.Count - 1 && frames[currentIndex + 1].timeOffset < currentTime)
            {
                currentIndex++;
            }

            if (currentIndex >= frames.Count - 1)
            {
                if (tracker != null)
                {
                    tracker.OnTrainingCompleted();
                }
                StopPlayback();
                GameManager.instance.ReturnToMenu();
                yield break;
            }

            GhostFrame currentF = frames[currentIndex];
            GhostFrame nextF = frames[currentIndex + 1];

            float t = (currentTime - currentF.timeOffset) / (nextF.timeOffset - currentF.timeOffset);

            Vector3 interpHeadPos = Vector3.Lerp(currentF.headPosition, nextF.headPosition, t);
            Quaternion interpHeadRot = Quaternion.Slerp(currentF.headRotation, nextF.headRotation, t);

            Vector3 interpHandPos = Vector3.Lerp(currentF.handPosition, nextF.handPosition, t);
            Quaternion interpHandRot = Quaternion.Slerp(currentF.handRotation, nextF.handRotation, t);

            if (ghostHead != null)
            {
                ghostHead.localPosition = interpHeadPos;
                ghostHead.localRotation = interpHeadRot * initialHeadRotation * Quaternion.Euler(headRotationOffset);
            }

            if (ghostHandRb != null)
            {
                Vector3 worldHandPos = spawnedGhost.transform.TransformPoint(interpHandPos);
                Quaternion worldHandRot = spawnedGhost.transform.rotation * interpHandRot;

                ghostHandRb.MovePosition(worldHandPos);
                ghostHandRb.MoveRotation(worldHandRot);
            }

            yield return new WaitForFixedUpdate();
        }
    }
}
