using WebsiteMonitor.Modules.Monitoring.Models;

namespace WebsiteMonitor.Modules.Monitoring.Repositories;

public interface IMonitorRepository
{
    Task<IReadOnlyList<MonitoredSite>> GetAllAsync(CancellationToken cancellationToken);
    Task AddAsync(MonitoredSite site, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken);
}
