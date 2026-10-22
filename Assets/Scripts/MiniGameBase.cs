using UnityEngine;

public abstract class MiniGameBase : MonoBehaviour
{
    public virtual IGameMetricsTracker MetricsTracker => null;

    public abstract void StartGame();
    public abstract void StopGame();
}