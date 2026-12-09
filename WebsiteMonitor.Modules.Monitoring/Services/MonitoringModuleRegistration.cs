using Microsoft.Extensions.DependencyInjection;

namespace WebsiteMonitor.Modules.Monitoring.Services;

public static class MonitoringModuleRegistration
{
    public static IServiceCollection AddMonitoringModule(this IServiceCollection services)
    {
        return services;
    }
}
