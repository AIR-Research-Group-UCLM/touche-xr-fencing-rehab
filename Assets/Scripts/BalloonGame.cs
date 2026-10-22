using UnityEngine;
using System.Collections;

public class BalloonGame : MiniGameBase
{
    public BalloonSpawner spawner;
    public BalloonMetricsTracker tracker;

    public override IGameMetricsTracker MetricsTracker
    {
        get
        {
            if (tracker == null) tracker = GetComponent<BalloonMetricsTracker>();
            if (tracker == null) tracker = gameObject.AddComponent<BalloonMetricsTracker>();
            return tracker;
        }
    }

    void Awake()
    {
        if (tracker == null) tracker = GetComponent<BalloonMetricsTracker>();
        if (tracker == null) tracker = gameObject.AddComponent<BalloonMetricsTracker>();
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