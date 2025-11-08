using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Domin.Interfaces
{
    public interface IAnomalyService
    {
        string Name { get; }
        Task<AnomalyResult?> EvaluateAsync(ServerStatistics previous, ServerStatistics current);
    }
}