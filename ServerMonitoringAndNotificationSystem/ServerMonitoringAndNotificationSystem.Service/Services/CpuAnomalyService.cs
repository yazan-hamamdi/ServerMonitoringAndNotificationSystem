using ServerMonitoringAndNotificationSystem.Domin.configuration;
using ServerMonitoringAndNotificationSystem.Domin.Interfaces;
using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Service.Services
{
    public class CpuAnomalyService : IAnomalyService
    {
        private readonly AnomalyDetectionConfig _config;
        public string Name => AnomalyNames.CpuAnomaly;

        public CpuAnomalyService(AnomalyDetectionConfig config)
        {
            _config = config;
        }

        public Task<AnomalyResult?> EvaluateAsync(ServerStatistics previous, ServerStatistics current)
        {
            if (current.CpuUsage > previous.CpuUsage * (1 + _config.CpuUsageAnomalyThresholdPercentage))
            {
                return Task.FromResult<AnomalyResult?>(new AnomalyResult
                {
                    ServerIdentifier = current.ServerIdentifier,
                    Metric = AnomalyNames.CpuAnomaly,
                    CurrentValue = current.CpuUsage,
                    PreviousValue = previous.CpuUsage,
                    Threshold = previous.CpuUsage * (1 + _config.CpuUsageAnomalyThresholdPercentage),
                    IsCritical = false
                });
            }

            return Task.FromResult<AnomalyResult?>(null);
        }
    }
}