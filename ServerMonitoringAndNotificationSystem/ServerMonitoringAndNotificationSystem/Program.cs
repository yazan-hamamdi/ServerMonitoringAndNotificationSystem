using System.Text.Json;
using ServerMonitoringAndNotificationSystem.Services;
using RabbitMQService.Services;
using ServerMonitoringAndNotificationSystem.Domin.Interfaces;
using ServerMonitoringAndNotificationSystem.Domin.configuration;
using Microsoft.Extensions.DependencyInjection;
using ServerMonitoringAndNotificationSystem.Db.Repositories;
using ServerMonitoringAndNotificationSystem.Domin.Models;

var json = await File.ReadAllTextAsync("appsettings.json");
var root = JsonSerializer.Deserialize<JsonElement>(json);

var statsConfig = JsonSerializer.Deserialize<ServerStatisticsConfig>(
    root.GetProperty("ServerStatisticsConfig").ToString());

var rabbitConfig = JsonSerializer.Deserialize<RabbitMqConfig>(
    root.GetProperty("RabbitMqConfig").ToString());

var mongoConfig = JsonSerializer.Deserialize<MongoDbConfig>(
    root.GetProperty("MongoDbSettings").ToString());

// ========================
// 2️⃣ Configure DI Container
// ========================
var services = new ServiceCollection();

// Configs
services.AddSingleton(statsConfig);
services.AddSingleton(rabbitConfig);  // Must register before Producer or Consumer
services.AddSingleton(mongoConfig);

// Publisher services
services.AddSingleton<IStatisticsCollector, StatisticsCollector>();
services.AddSingleton<IMessageProducer, RabbitMQProducer>();
services.AddSingleton<IServerStatisticsService, ServerStatisticsService>();

// Consumer services
services.AddSingleton<IStatisticsRepository, MongoDbStatisticsRepository>();
services.AddSingleton<IMessageConsumer>(sp =>
    new RabbitMqConsumer(
        sp.GetRequiredService<RabbitMqConfig>().HostName,
        sp.GetRequiredService<RabbitMqConfig>().Exchange,
        sp.GetRequiredService<RabbitMqConfig>().Queue,
        sp.GetRequiredService<RabbitMqConfig>().RoutingKey));

// ========================
// 3️⃣ Build service provider
// ========================
var provider = services.BuildServiceProvider();

// Publisher
var producerService = provider.GetRequiredService<IServerStatisticsService>();

// Consumer
var consumer = provider.GetRequiredService<IMessageConsumer>();
var repository = provider.GetRequiredService<IStatisticsRepository>();

// ========================
// 4️⃣ Cancellation token for graceful shutdown
// ========================
var cts = new CancellationTokenSource();
Console.CancelKeyPress += (s, e) =>
{
    e.Cancel = true;
    cts.Cancel();
    Console.WriteLine("🛑 Stopping all services...");
};

// ========================
// 5️⃣ Start Consumer in background
// ========================
_ = Task.Run(async () =>
{
    Console.WriteLine("🚀 Starting Message Consumer...");
    await consumer.StartConsumingAsync(async message =>
    {
        try
        {
            var stats = JsonSerializer.Deserialize<ServerStatistics>(message);
            if (stats != null)
            {
                await repository.SaveStatisticsAsync(stats);
                Console.WriteLine($"✅ Saved stats for {stats.Timestamp:u} | CPU: {stats.CpuUsage}% | Memory: {stats.MemoryUsage} MB");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error processing message: {ex.Message}");
        }
    });
});

// ========================
// 6️⃣ Start Publisher
// ========================
Console.WriteLine("📡 Starting Publisher & Consumer...");
await producerService.RunAsync(cts.Token);