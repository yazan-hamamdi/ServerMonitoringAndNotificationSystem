using Microsoft.AspNetCore.SignalR;
using ServerMonitoringAndNotificationSystem.Domin.Interfaces;
using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.SignalR.Services
{
    public class SignalRAlertService : IAlertService
    {
        private readonly IHubContext<AlertsHub> _hubContext;

        public SignalRAlertService(IHubContext<AlertsHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendAlertAsync(AnomalyResult alert)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveAlert", alert);
        }
    }
}