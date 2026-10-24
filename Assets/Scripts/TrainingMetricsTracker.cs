using UnityEngine;
using System.Collections.Generic;

public class TrainingMetricsTracker : MonoBehaviour, IGameMetricsTracker
{
    public static TrainingMetricsTracker instance;

    [Header("References")]
    public Transform playerHead;

    [Header("Training Metrics State")]
    private int totalParries = 0;
    private int totalHitsReceived = 0;
    private int parryEvent = 0;
    private int hitReceivedEvent = 0;

    private Vector3 baselineHeadPos = Vector3.zero;
    private Vector3 baselineForward = Vector3.forward;
    private bool hasBaseline = false;

    private List<string> pendingEvents = new List<string>();

    public float DefenseRatio
    {
        get
        {
            int total = totalParries + totalHitsReceived;
            if (total == 0) return 100f;
            return ((float)totalParries / total) * 100f;
        }
    }

    void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(this);
    }

    void Start()
    {
        EnsurePlayerHead();
    }

    private void EnsurePlayerHead()
    {
        if (playerHead == null)
        {
            GameObject g = GameObject.Find("CenterEyeAnchor");
            if (g != null) playerHead = g.transform;
            else if (Camera.main != null) playerHead = Camera.main.transform;
        }
    }

    public void CalibrateBaseline()
    {
        EnsurePlayerHead();
        if (playerHead != null)
        {
            baselineHeadPos = playerHead.position;
            Vector3 fwd = new Vector3(playerHead.forward.x, 0f, playerHead.forward.z).normalized;
            baselineForward = (fwd != Vector3.zero) ? fwd : Vector3.forward;
            hasBaseline = true;
        }
    }

    public float GetCurrentDodgeDistance()
    {
        EnsurePlayerHead();
        if (!hasBaseline || playerHead == null) return 0f;

        Vector3 displacement = playerHead.position - baselineHeadPos;
        // Dodge backward is movement in the opposite direction of baselineForward
        float backwardDisplacement = -Vector3.Dot(displacement, baselineForward);
        return Mathf.Max(0f, backwardDisplacement);
    }

    public string GetHeaderColumns()
    {
        return "TotalParries,TotalHitsReceived,ParryEvent,HitReceivedEvent,DefenseRatio,DodgeDistance,GameEvent";
    }

    public string GetRowValues()
    {
        int parryToLog = parryEvent;
        int hitToLog = hitReceivedEvent;
        parryEvent = 0;
        hitReceivedEvent = 0;

        float currentDodge = GetCurrentDodgeDistance();

        string eventsToLog = pendingEvents.Count > 0 ? string.Join(";", pendingEvents) : "None";
        pendingEvents.Clear();

        return string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "{0},{1},{2},{3},{4:F2},{5:F4},{6}",
            totalParries,
            totalHitsReceived,
            parryToLog,
            hitToLog,
            DefenseRatio,
            currentDodge,
            eventsToLog
        );
    }

    public void ResetMetrics()
    {
        totalParries = 0;
        totalHitsReceived = 0;
        parryEvent = 0;
        hitReceivedEvent = 0;
        pendingEvents.Clear();

        CalibrateBaseline();
    }

    public void OnParry()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        totalParries++;
        parryEvent = 1;
        pendingEvents.Add("Parry");
    }

    public void OnHitReceived()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        totalHitsReceived++;
        hitReceivedEvent = 1;
        pendingEvents.Add("HitReceived");
    }

    public void OnTrainingCompleted()
    {
        pendingEvents.Add("TrainingCompleted");
    }
}
