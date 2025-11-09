using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Domin.Interfaces
{
    public interface IAlertService
    {
        Task SendAlertAsync(AnomalyResult alert);
    }
}