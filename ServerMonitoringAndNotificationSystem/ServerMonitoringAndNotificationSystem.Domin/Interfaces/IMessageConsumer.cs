namespace ServerMonitoringAndNotificationSystem.Domin.Interfaces
{
    public interface IMessageConsumer
    {
        Task StartConsumingAsync(Func<string, Task> handleMessage);
    }
}