using MongoDB.Driver;
using ServerMonitoringAndNotificationSystem.Domin.configuration;
using ServerMonitoringAndNotificationSystem.Domin.Interfaces;
using ServerMonitoringAndNotificationSystem.Domin.Models;

namespace ServerMonitoringAndNotificationSystem.Db.Repositories
{
    public class MongoDbStatisticsRepository : IStatisticsRepository
    {
        private readonly IMongoCollection<ServerStatistics> _statisticsCollection;

        public MongoDbStatisticsRepository(MongoDbConfig settings)
        {
            var client = new MongoClient(settings.MongoDbConnection);
            var database = client.GetDatabase(settings.Database);
            _statisticsCollection = database.GetCollection<ServerStatistics>(settings.Collection);
        }

        public async Task SaveStatisticsAsync(ServerStatistics stats)
        {
            await _statisticsCollection.InsertOneAsync(stats);
        }

        public async Task<ServerStatistics?> GetLatestStatisticsAsync(string serverIdentifier)
        {
            var filter = Builders<ServerStatistics>.Filter.Eq(s => s.ServerIdentifier, serverIdentifier);
            return await _statisticsCollection
                .Find(filter)
                .SortByDescending(s => s.Timestamp)
                .FirstOrDefaultAsync();
        }
    }
}