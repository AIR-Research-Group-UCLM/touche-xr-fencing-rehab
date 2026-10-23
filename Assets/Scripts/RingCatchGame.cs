using UnityEngine;

public class RingCatchGame : MiniGameBase
{
    public RingCatchSpawner spawner;
    public RingCatchMetricsTracker tracker;

    public override IGameMetricsTracker MetricsTracker
    {
        get
        {
            if (tracker == null) tracker = GetComponent<RingCatchMetricsTracker>();
            if (tracker == null) tracker = gameObject.AddComponent<RingCatchMetricsTracker>();
            return tracker;
        }
    }

    void Awake()
    {
        if (tracker == null) tracker = GetComponent<RingCatchMetricsTracker>();
        if (tracker == null) tracker = gameObject.AddComponent<RingCatchMetricsTracker>();
    }

    public override void StartGame()
    {
        if (spawner != null)
        {
            spawner.StartSpawning();
        }
    }

    public override void StopGame()
    {
        if (spawner != null)
        {
            spawner.StopSpawning();
        }
    }
}