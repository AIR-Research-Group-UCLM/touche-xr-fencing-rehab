using UnityEngine;
using System.Collections;

public class BalloonGame : MiniGameBase
{
    public BalloonSpawner spawner;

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