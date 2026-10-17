using UnityEngine;
using System.Collections;
using System.IO;
using System;

public class GhostRecorder : MiniGameBase
{
    public static GhostRecorder instance;

    [Header("Tracking References")]
    public Transform trackingSpaceCenter;
    public Transform headAnchor;
    public Transform rightHandAnchor;

    [Header("Recording Settings")]
    public float recordFrequency = 50f; // fps
    public float maxRecordTime = 60f; // seconds

    private bool isRecording = false;
    private float recordingStartTime;
    private GhostRecording currentRecording;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public override void StartGame()
    {
        StartRecording();
    }

    public override void StopGame()
    {
        StopRecording();
    }

    public bool IsRecording()
    {
        return isRecording;
    }

    public void StartRecording()
    {
        if (isRecording) return;

        currentRecording = new GhostRecording();
        recordingStartTime = Time.time;
        isRecording = true;

        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ToggleStateDisplay(true);
            ScoreManager.instance.ChangeState("RECORDING...", Color.red);
        }

        if (HapticManager.instance != null)
        {
            HapticManager.instance.TriggerVibration(0.5f, 0.5f, 0.2f);
        }

        StartCoroutine(RecordRoutine());
    }

    public void StopRecording()
    {
        if (!isRecording) return;

        isRecording = false;
        StopAllCoroutines();
        
        currentRecording.totalDuration = Time.time - recordingStartTime;
        
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ChangeState("RECORDED", Color.green);
        }

        if (HapticManager.instance != null)
        {
            HapticManager.instance.TriggerVibration(0.5f, 0.5f, 0.5f);
        }

        string defaultName = "GhostRecord_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
        SaveRecording(defaultName);
    }

    private IEnumerator RecordRoutine()
    {
        float waitTime = 1f / recordFrequency;

        while (isRecording)
        {
            if (Time.time - recordingStartTime >= maxRecordTime)
            {
                StopRecording();
                yield break;
            }

            if (trackingSpaceCenter != null && headAnchor != null && rightHandAnchor != null)
            {
                GhostFrame frame = new GhostFrame();
                frame.timeOffset = Time.time - recordingStartTime;
                
                frame.headPosition = trackingSpaceCenter.InverseTransformPoint(headAnchor.position);
                frame.headRotation = Quaternion.Inverse(trackingSpaceCenter.rotation) * headAnchor.rotation;
                
                frame.handPosition = trackingSpaceCenter.InverseTransformPoint(rightHandAnchor.position);
                frame.handRotation = Quaternion.Inverse(trackingSpaceCenter.rotation) * rightHandAnchor.rotation;

                currentRecording.frames.Add(frame);
            }

            yield return new WaitForSeconds(waitTime);
        }
    }

    public static string GetRecordingsDirectory()
    {
        return RecordsPaths.Ghosts;
    }

    private void SaveRecording(string name)
    {
        currentRecording.recordName = name;
        
        string folderPath = GetRecordingsDirectory();

        string safeName = string.Join("_", name.Split(Path.GetInvalidFileNameChars()));
        string filePath = Path.Combine(folderPath, safeName + ".json");

        string json = JsonUtility.ToJson(currentRecording, true);
        File.WriteAllText(filePath, json);

        Debug.Log("Ghost recording saved: " + filePath);
        
        if (GameManager.instance != null)
        {
            GameManager.instance.ReturnToMenu();
        }
    }
}
