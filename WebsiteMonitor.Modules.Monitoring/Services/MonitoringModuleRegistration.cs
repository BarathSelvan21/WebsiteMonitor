using Microsoft.Extensions.DependencyInjection;
using WebsiteMonitor.Modules.Monitoring.Repositories;

namespace WebsiteMonitor.Modules.Monitoring.Services;

public static class MonitoringModuleRegistration
{
    public static IServiceCollection AddMonitoringModule(this IServiceCollection services)
    {
        services.AddScoped<IMonitorRepository, MonitorRepository>();
        return services;
    }
}
