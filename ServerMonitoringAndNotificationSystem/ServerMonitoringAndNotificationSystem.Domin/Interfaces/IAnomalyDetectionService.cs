using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Domin.Interfaces
{
    public interface IAnomalyDetectionService
    {
        Task CheckForAnomaliesAsync(ServerStatistics current);
    }
}