using UnityEngine;
using System.Collections;

public class RingGame : MiniGameBase
{
    public RingSpawner spawner;
    public RingMetricsTracker tracker;

    public override IGameMetricsTracker MetricsTracker
    {
        get
        {
            if (tracker == null) tracker = GetComponent<RingMetricsTracker>();
            if (tracker == null) tracker = gameObject.AddComponent<RingMetricsTracker>();
            return tracker;
        }
    }

    void Awake()
    {
        if (tracker == null) tracker = GetComponent<RingMetricsTracker>();
        if (tracker == null) tracker = gameObject.AddComponent<RingMetricsTracker>();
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