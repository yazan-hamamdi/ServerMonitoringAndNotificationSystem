using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using ServerMonitoringAndNotificationSystem.Domin.Models;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var hubUrl = config["SignalRConfig:SignalRUrl"];

var connection = new HubConnectionBuilder()
    .WithUrl(hubUrl)
    .WithAutomaticReconnect()
    .Build();

connection.On<AnomalyResult>("ReceiveAlert", alert =>
{
    Console.WriteLine($"[{alert.ServerIdentifier}] {alert.PreviousValue} - {alert.Metric}: {alert.CurrentValue}");
});

await connection.StartAsync();
await Task.Delay(-1);