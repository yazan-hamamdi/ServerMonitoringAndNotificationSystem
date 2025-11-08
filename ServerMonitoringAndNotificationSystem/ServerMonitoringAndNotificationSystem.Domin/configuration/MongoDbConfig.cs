namespace ServerMonitoringAndNotificationSystem.Domin.configuration
{
    public class MongoDbConfig
    {
        public string MongoDbConnection { get; set; } = string.Empty;
        public string Database { get; set; } = string.Empty;
        public string Collection { get; set; } = string.Empty;
    }
}