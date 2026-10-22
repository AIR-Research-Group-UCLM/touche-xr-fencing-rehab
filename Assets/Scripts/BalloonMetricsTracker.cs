using UnityEngine;
using System.Collections.Generic;

public class BalloonMetricsTracker : MonoBehaviour, IGameMetricsTracker
{
    public static BalloonMetricsTracker instance;

    [Header("Balloons Metrics State")]
    private int totalGeneratedBalloons = 0;
    private int balloonsHit = 0;
    private int balloonsMissed = 0;
    private float lastReloadDuration = 0f;
    private bool isWeaponArmed = true;
    private List<string> pendingEvents = new List<string>();

    void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this) Destroy(this);
    }

    public string GetHeaderColumns()
    {
        return "TotalGeneratedBalloons,BalloonsHit,BalloonsMissed,TimeToReload,IsArmed,ObjectiveCompleted,GameEvent";
    }

    public string GetRowValues()
    {
        float reloadToLog = lastReloadDuration;
        lastReloadDuration = 0f;

        string eventsToLog = pendingEvents.Count > 0 ? string.Join(";", pendingEvents) : "None";
        pendingEvents.Clear();

        int objCompleted = (GameManager.instance != null && GameManager.instance.IsObjectiveCompleted()) ? 1 : 0;
        int armedInt = isWeaponArmed ? 1 : 0;

        return string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "{0},{1},{2},{3:F3},{4},{5},{6}",
            totalGeneratedBalloons,
            balloonsHit,
            balloonsMissed,
            reloadToLog,
            armedInt,
            objCompleted,
            eventsToLog
        );
    }

    public void ResetMetrics()
    {
        totalGeneratedBalloons = 0;
        balloonsHit = 0;
        balloonsMissed = 0;
        lastReloadDuration = 0f;
        isWeaponArmed = true;
        pendingEvents.Clear();
    }

    public void OnBalloonSpawned()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        totalGeneratedBalloons++;
        pendingEvents.Add("BalloonSpawned");
    }

    public void OnBalloonHit()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        balloonsHit++;
        pendingEvents.Add("BalloonHit");
    }

    public void OnBalloonMissed()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        balloonsMissed++;
        pendingEvents.Add("BalloonMissed");
    }

    public void OnWeaponDisarmed()
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        isWeaponArmed = false;
        pendingEvents.Add("WeaponDisarmed");
    }

    public void OnWeaponReloaded(float reloadDuration)
    {
        if (DataLogger.instance != null && !DataLogger.instance.IsLogging()) return;
        isWeaponArmed = true;
        if (reloadDuration > 0f)
        {
            lastReloadDuration = reloadDuration;
        }
        pendingEvents.Add("WeaponReloaded");
    }

    public void ResetWeaponState()
    {
        isWeaponArmed = true;
        lastReloadDuration = 0f;
    }
}
