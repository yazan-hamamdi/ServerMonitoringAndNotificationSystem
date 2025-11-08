using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Domin.Interfaces
{
    public interface IStatisticsRepository
    {
        Task SaveStatisticsAsync(ServerStatistics stats);
        Task<ServerStatistics?> GetLatestStatisticsAsync(string serverIdentifier);
    }
}