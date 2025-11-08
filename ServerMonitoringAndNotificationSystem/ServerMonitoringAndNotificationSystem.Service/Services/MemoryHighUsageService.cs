using ServerMonitoringAndNotificationSystem.Domin.configuration;
using ServerMonitoringAndNotificationSystem.Domin.Interfaces;
using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Service.Services
{
    public class MemoryHighUsageService : IAnomalyService
    {
        private readonly AnomalyDetectionConfig _config;
        public string Name => AnomalyNames.MemoryHighUsage;

        public MemoryHighUsageService(AnomalyDetectionConfig config)
        {
            _config = config;
        }

        public Task<AnomalyResult?> EvaluateAsync(ServerStatistics previous, ServerStatistics current)
        {
            double totalMemory = current.MemoryUsage + current.AvailableMemory;
            if (totalMemory == 0) return Task.FromResult<AnomalyResult?>(null);

            double usagePercent = current.MemoryUsage / totalMemory;
            if (usagePercent > _config.MemoryUsageThresholdPercentage)
            {
                return Task.FromResult<AnomalyResult?>(new AnomalyResult
                {
                    ServerIdentifier = current.ServerIdentifier,
                    Metric = AnomalyNames.MemoryHighUsage,
                    CurrentValue = usagePercent * 100,
                    Threshold = _config.MemoryUsageThresholdPercentage * 100,
                    IsCritical = true
                });
            }

            return Task.FromResult<AnomalyResult?>(null);
        }
    }
}