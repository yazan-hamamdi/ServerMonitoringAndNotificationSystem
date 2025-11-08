using ServerMonitoringAndNotificationSystem.Domin.configuration;
using ServerMonitoringAndNotificationSystem.Domin.Interfaces;
using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Service.Services
{
    public class MemoryAnomalyService : IAnomalyService
    {
        private readonly AnomalyDetectionConfig _config;
        public string Name => AnomalyNames.MemoryAnomaly;

        public MemoryAnomalyService(AnomalyDetectionConfig config)
        {
            _config = config;
        }

        public Task<AnomalyResult?> EvaluateAsync(ServerStatistics previous, ServerStatistics current)
        {
            if (current.MemoryUsage > previous.MemoryUsage * (1 + _config.MemoryUsageAnomalyThresholdPercentage))
            {
                return Task.FromResult<AnomalyResult?>(new AnomalyResult
                {
                    ServerIdentifier = current.ServerIdentifier,
                    Metric = AnomalyNames.MemoryAnomaly,
                    CurrentValue = current.MemoryUsage,
                    PreviousValue = previous.MemoryUsage,
                    Threshold = previous.MemoryUsage * (1 + _config.MemoryUsageAnomalyThresholdPercentage),
                    IsCritical = false
                });
            }

            return Task.FromResult<AnomalyResult?>(null);
        }
    }

}