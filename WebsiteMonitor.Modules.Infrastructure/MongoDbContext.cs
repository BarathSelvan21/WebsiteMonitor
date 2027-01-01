using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using WebsiteMonitor.Modules.Infrastructure.Configuration;

namespace WebsiteMonitor.Modules.Infrastructure
{
    public class MongoDbContext
    {
        public IMongoDatabase Database { get; }

        public MongoDbContext(
            IMongoClient mongoClient,
            IOptions<MongoDbSettings> options)
        {
            var settings = options.Value;

            Database = mongoClient.GetDatabase(settings.DatabaseName);

            Database.RunCommand<BsonDocument>(
                new BsonDocument("ping", 1));
        }
    }
}