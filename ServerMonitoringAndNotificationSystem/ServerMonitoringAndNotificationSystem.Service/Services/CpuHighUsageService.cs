using ServerMonitoringAndNotificationSystem.Domin.configuration;
using ServerMonitoringAndNotificationSystem.Domin.Interfaces;
using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Service.Services
{
    public class CpuHighUsageService : IAnomalyService
    {
        private readonly AnomalyDetectionConfig _config;
        public string Name => AnomalyNames.CpuHighUsage;

        public CpuHighUsageService(AnomalyDetectionConfig config)
        {
            _config = config;
        }

        public Task<AnomalyResult?> EvaluateAsync(ServerStatistics previous, ServerStatistics current)
        {
            if (current.CpuUsage > _config.CpuUsageThresholdPercentage * 100)
            {
                return Task.FromResult<AnomalyResult?>(new AnomalyResult
                {
                    ServerIdentifier = current.ServerIdentifier,
                    Metric = AnomalyNames.CpuHighUsage,
                    CurrentValue = current.CpuUsage,
                    Threshold = _config.CpuUsageThresholdPercentage * 100,
                    IsCritical = true
                });
            }

            return Task.FromResult<AnomalyResult?>(null);
        }
    }
}