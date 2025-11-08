using ServerMonitoringAndNotificationSystem.Domin.Interfaces;
using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Service.Services
{
    public class AnomalyDetectionService : IAnomalyDetectionService
    {
        private readonly IStatisticsRepository _repository;
        private readonly IEnumerable<IAnomalyService> _anomalyServices;
        private readonly IAlertService _alertService;

        public AnomalyDetectionService(
            IStatisticsRepository repository,
            IEnumerable<IAnomalyService> services,
            IAlertService alertService
            )
        {
            _repository = repository;
            _anomalyServices = services;
            _alertService = alertService;
        }

        public async Task CheckForAnomaliesAsync(ServerStatistics current)
        {
            var previous = await _repository.GetLatestStatisticsAsync(current.ServerIdentifier);
            if (previous == null)
            {
                await _repository.SaveStatisticsAsync(current);
                return;
            }

            var alerts = new List<AnomalyResult>();

            foreach (var service in _anomalyServices)
            {
                var result = await service.EvaluateAsync(previous, current);
                if (result != null)
                    alerts.Add(result);
            }

            await _repository.SaveStatisticsAsync(current);

            foreach (var alert in alerts)
            {
                await _alertService.SendAlertAsync(alert);
            }
        }
    }
}