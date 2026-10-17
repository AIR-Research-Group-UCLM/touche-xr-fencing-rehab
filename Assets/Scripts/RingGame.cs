using UnityEngine;
using System.Collections;

public class RingGame : MiniGameBase
{
    public RingSpawner spawner;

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