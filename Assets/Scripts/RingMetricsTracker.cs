using UnityEngine;
using System.Collections.Generic;

public class RingMetricsTracker : MonoBehaviour, IGameMetricsTracker
{
    public static RingMetricsTracker instance;

    [Header("Rings Metrics State")]
    private int totalGeneratedRings = 0;
    private int ringsHit = 0;
    private int ringsMissed = 0;
    private float lastImpactOffset = 0f;
    private List<string> pendingEvents = new List<string>();

    void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(this);
    }

    public string GetHeaderColumns()
    {
        return "TotalGeneratedRings,RingsHit,RingsMissed,RingImpactOffset,ObjectiveCompleted,GameEvent";
    }

    public string GetRowValues()
    {
        float offsetToLog = lastImpactOffset;
        lastImpactOffset = 0f; // Consume for this 30Hz frame

        string eventsToLog = pendingEvents.Count > 0 ? string.Join(";", pendingEvents) : "None";
        pendingEvents.Clear();

        int objCompleted = (GameManager.instance != null && GameManager.instance.IsObjectiveCompleted()) ? 1 : 0;

        return string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "{0},{1},{2},{3:F4},{4},{5}",
            totalGeneratedRings,
            ringsHit,
            ringsMissed,
            offsetToLog,
            objCompleted,
            eventsToLog
        );
    }

    public void ResetMetrics()
    {
        totalGeneratedRings = 0;
        ringsHit = 0;
        ringsMissed = 0;
        lastImpactOffset = 0f;
        pendingEvents.Clear();
    }

    // --- Events called by Ring Game elements ---
    public void OnRingSpawned()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        totalGeneratedRings++;
        pendingEvents.Add("RingSpawned");
    }

    public void OnRingHit(float impactOffset)
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        ringsHit++;
        // Ensure offset is strictly positive so filters like offset > 0 always capture hits
        lastImpactOffset = Mathf.Max(0.0001f, impactOffset);
        pendingEvents.Add("RingHit");
    }

    public void OnRingMissed()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        ringsMissed++;
        pendingEvents.Add("RingMissed");
    }
}
