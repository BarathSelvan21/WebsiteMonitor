namespace WebsiteMonitor.Modules.Infrastructure.Database;

public sealed class MongoDbContext
{
    public MongoDbContext(MongoDbSettings settings)
    {
        Settings = settings;
    }

    public MongoDbSettings Settings { get; }
}
