namespace ServerMonitoringAndNotificationSystem.Domin.Models
{
    public class AnomalyResult
    {
        public string ServerIdentifier { get; set; }
        public string Metric { get; set; }
        public double CurrentValue { get; set; }
        public double? PreviousValue { get; set; }
        public double? Threshold { get; set; }
        public bool IsCritical { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}