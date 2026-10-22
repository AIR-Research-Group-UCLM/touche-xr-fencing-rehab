public interface IGameMetricsTracker
{
    string GetHeaderColumns();
    string GetRowValues();
    void ResetMetrics();
}
