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
    public float recordFrequency = 10f; 

    private string filePath;
    private StreamWriter writer;
    private bool isLogging = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void StartLogging(string modeName)
    {
        if (isLogging) return;

        string folderPath = RecordsPaths.Minigames;

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string dominantHand = HapticManager.instance.dominantHand == DominantHand.Right ? "Right" : "Left";
        filePath = Path.Combine(folderPath, $"Kinematics_{modeName}_{timestamp}_{dominantHand}.csv");
        
        writer = new StreamWriter(filePath, false);
        writer.WriteLine("Time,HeadPosX,HeadPosY,HeadPosZ,HeadRotX,HeadRotY,HeadRotZ,LeftHandPosX,LeftHandPosY,LeftHandPosZ,LeftHandRotX,LeftHandRotY,LeftHandRotZ,RightHandPosX,RightHandPosY,RightHandPosZ,RightHandRotX,RightHandRotY,RightHandRotZ");

        isLogging = true;
        StartCoroutine(LogDataRoutine());
    }

    public void StopLogging()
    {
        if (!isLogging) return;

        isLogging = false;
        
        if (writer != null)
        {
            writer.Close();
            writer = null;
        }
    }

    private IEnumerator LogDataRoutine()
    {
        float waitTime = 1f / recordFrequency;

        while (isLogging)
        {
            if (headAnchor != null && leftHandAnchor != null && rightHandAnchor != null)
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