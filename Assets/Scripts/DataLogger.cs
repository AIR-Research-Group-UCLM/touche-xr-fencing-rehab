using UnityEngine;
using System.IO;
using System.Collections;
using System;

public class DataLogger : MonoBehaviour
{
    public static DataLogger instance;

    [Header("Quest references")]
    public Transform headAnchor;      
    public Transform leftHandAnchor;  
    public Transform rightHandAnchor; 

    [Header("Configuration")]
    public float recordFrequency = 30f;

    private string filePath;
    private StreamWriter writer;
    private bool isLogging = false;

    private IGameMetricsTracker currentTracker;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (headAnchor == null)
        {
            GameObject g = GameObject.Find("CenterEyeAnchor");
            if (g != null) headAnchor = g.transform;
            else if (Camera.main != null) headAnchor = Camera.main.transform;
        }
        if (leftHandAnchor == null)
        {
            GameObject g = GameObject.Find("LeftHandAnchor");
            if (g != null) leftHandAnchor = g.transform;
        }
        if (rightHandAnchor == null)
        {
            GameObject g = GameObject.Find("RightHandAnchor");
            if (g != null) rightHandAnchor = g.transform;
        }
    }

    public bool IsLogging()
    {
        return isLogging;
    }

    public void StartLogging(string modeName, IGameMetricsTracker tracker = null)
    {
        if (isLogging) return;

        currentTracker = tracker;
        if (currentTracker != null)
        {
            currentTracker.ResetMetrics();
        }

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string dominantHand = (HapticManager.instance != null && HapticManager.instance.dominantHand == DominantHand.Left) ? "Left" : "Right";
        string difficulty = DifficultyManager.instance != null ? DifficultyManager.instance.currentDifficulty.ToString() : "Normal";
        string subject = CalibrationSession.CurrentSubjectId();
        if (string.IsNullOrEmpty(subject))
        {
            subject = SubjectSession.SubjectId;
        }
        if (string.IsNullOrEmpty(subject))
        {
            subject = "S00";
        }

        string folderPath = RecordsPaths.GetMinigameDirectory(modeName, difficulty);
        filePath = Path.Combine(folderPath, $"Kinematics_{subject}_{modeName}_{difficulty}_{dominantHand}_{timestamp}.csv");
        
        writer = new StreamWriter(filePath, false);

        string baseHeader = "Time,HeadPosX,HeadPosY,HeadPosZ,HeadRotX,HeadRotY,HeadRotZ,LeftHandPosX,LeftHandPosY,LeftHandPosZ,LeftHandRotX,LeftHandRotY,LeftHandRotZ,RightHandPosX,RightHandPosY,RightHandPosZ,RightHandRotX,RightHandRotY,RightHandRotZ";
        string extraHeader = (currentTracker != null && !string.IsNullOrEmpty(currentTracker.GetHeaderColumns()))
            ? "," + currentTracker.GetHeaderColumns()
            : "";

        writer.WriteLine(baseHeader + extraHeader);

        isLogging = true;
        StartCoroutine(LogDataRoutine());
    }

    public void StopLogging()
    {
        if (!isLogging) return;

        isLogging = false;
        currentTracker = null;
        
        if (writer != null)
        {
            writer.Flush();
            writer.Close();
            writer = null;
        }
    }

    private IEnumerator LogDataRoutine()
    {
        float waitTime = 1f / recordFrequency;

        while (isLogging)
        {
            if (headAnchor != null && leftHandAnchor != null && rightHandAnchor != null && writer != null)
            {
                string line = string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    "{0:F3},{1:F4},{2:F4},{3:F4},{4:F4},{5:F4},{6:F4},{7:F4},{8:F4},{9:F4},{10:F4},{11:F4},{12:F4},{13:F4},{14:F4},{15:F4},{16:F4},{17:F4},{18:F4}",
                    Time.time,
                    headAnchor.position.x, headAnchor.position.y, headAnchor.position.z,
                    headAnchor.eulerAngles.x, headAnchor.eulerAngles.y, headAnchor.eulerAngles.z,
                    leftHandAnchor.position.x, leftHandAnchor.position.y, leftHandAnchor.position.z,
                    leftHandAnchor.eulerAngles.x, leftHandAnchor.eulerAngles.y, leftHandAnchor.eulerAngles.z,
                    rightHandAnchor.position.x, rightHandAnchor.position.y, rightHandAnchor.position.z,
                    rightHandAnchor.eulerAngles.x, rightHandAnchor.eulerAngles.y, rightHandAnchor.eulerAngles.z
                );

                if (currentTracker != null)
                {
                    string extraValues = currentTracker.GetRowValues();
                    if (!string.IsNullOrEmpty(extraValues))
                    {
                        line += "," + extraValues;
                    }
                }

                writer.WriteLine(line);
            }
            yield return new WaitForSeconds(waitTime);
        }
    }

    void OnApplicationQuit()
    {
        StopLogging();
    }
}