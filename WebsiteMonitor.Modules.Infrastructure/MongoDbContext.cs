using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WebsiteMonitor.Modules.Infrastructure.Configuration;

namespace WebsiteMonitor.Modules.Infrastructure;

public sealed class MongoDbContext
{
    public IMongoDatabase Database { get; }

    public MongoDbContext(IMongoClient client, IOptions<MongoDbSettings> options)
    {
        Database = client.GetDatabase(options.Value.DatabaseName);
    }
}
