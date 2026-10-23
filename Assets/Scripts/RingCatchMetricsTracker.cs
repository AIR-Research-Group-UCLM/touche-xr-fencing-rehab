using UnityEngine;
using System.Collections.Generic;

public class RingCatchMetricsTracker : MonoBehaviour, IGameMetricsTracker
{
    public static RingCatchMetricsTracker instance;

    [Header("References")]
    public Transform playerHead;

    [Header("Ring Catch Metrics State")]
    private int totalGeneratedRings = 0;
    private int ringsHit = 0;
    private int ringsMissed = 0;
    private float lastCatchHeight = 0f;
    private float lastCatchDistance = 0f;
    private List<string> pendingEvents = new List<string>();

    void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(this);
    }

    void Start()
    {
        if (playerHead == null)
        {
            GameObject g = GameObject.Find("CenterEyeAnchor");
            if (g != null) playerHead = g.transform;
            else if (Camera.main != null) playerHead = Camera.main.transform;
        }
    }

    public string GetHeaderColumns()
    {
        return "TotalGeneratedRings,RingsHit,RingsMissed,CatchHeight,CatchDistance,ObjectiveCompleted,GameEvent";
    }

    public string GetRowValues()
    {
        float heightToLog = lastCatchHeight;
        float distanceToLog = lastCatchDistance;

        lastCatchHeight = 0f;
        lastCatchDistance = 0f;

        string eventsToLog = pendingEvents.Count > 0 ? string.Join(";", pendingEvents) : "None";
        pendingEvents.Clear();

        int objCompleted = (GameManager.instance != null && GameManager.instance.IsObjectiveCompleted()) ? 1 : 0;

        return string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "{0},{1},{2},{3:F4},{4:F4},{5},{6}",
            totalGeneratedRings,
            ringsHit,
            ringsMissed,
            heightToLog,
            distanceToLog,
            objCompleted,
            eventsToLog
        );
    }

    public void ResetMetrics()
    {
        totalGeneratedRings = 0;
        ringsHit = 0;
        ringsMissed = 0;
        lastCatchHeight = 0f;
        lastCatchDistance = 0f;
        pendingEvents.Clear();
    }

    public void OnRingSpawned()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        totalGeneratedRings++;
        pendingEvents.Add("RingSpawned");
    }

    public void OnRingCaught(Vector3 catchPosition)
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        ringsHit++;

        lastCatchHeight = Mathf.Max(0.0001f, catchPosition.y);

        if (playerHead != null)
        {
            lastCatchDistance = Mathf.Max(0.0001f, Mathf.Abs(catchPosition.z - playerHead.position.z));
        }
        else
        {
            lastCatchDistance = Mathf.Max(0.0001f, Mathf.Abs(catchPosition.z));
        }

        pendingEvents.Add("RingCaught");
    }

    public void OnRingMissed()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        ringsMissed++;
        pendingEvents.Add("RingMissed");
    }
}
