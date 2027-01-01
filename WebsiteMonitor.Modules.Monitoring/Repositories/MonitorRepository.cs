using MongoDB.Driver;
using WebsiteMonitor.Modules.Infrastructure;
using WebsiteMonitor.Modules.Monitoring.Models;

namespace WebsiteMonitor.Modules.Monitoring.Repositories;

public sealed class MonitorRepository(MongoDbContext context) : IMonitorRepository
{
    private readonly IMongoCollection<MonitoredSite> _sites =
        context.Database.GetCollection<MonitoredSite>("monitoredSites");

    public async Task<IReadOnlyList<MonitoredSite>> GetAllAsync(CancellationToken cancellationToken) =>
        await _sites.Find(FilterDefinition<MonitoredSite>.Empty).ToListAsync(cancellationToken);

    public Task AddAsync(MonitoredSite site, CancellationToken cancellationToken) =>
        _sites.InsertOneAsync(site, cancellationToken: cancellationToken);

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var result = await _sites.DeleteOneAsync(site => site.Id == id, cancellationToken);
        return result.DeletedCount > 0;
    }
}
