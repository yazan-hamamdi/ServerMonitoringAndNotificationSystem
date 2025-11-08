namespace ServerMonitoringAndNotificationSystem.Domin.configuration
{
    public class RabbitMqConfig
    {
        public string HostName { get; set; }
        public string Exchange { get; set; }
        public string ExchangeType { get; set; }
        public string Queue { get; set; }
        public string RoutingKey { get; set; }
    }
}