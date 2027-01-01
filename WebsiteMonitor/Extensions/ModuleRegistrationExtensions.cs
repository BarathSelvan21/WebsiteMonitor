using Microsoft.Extensions.DependencyInjection;
using WebsiteMonitor.Modules.Authentication.Services;
using WebsiteMonitor.Modules.Monitoring.Services;
using WebsiteMonitor.Modules.Notification.Services;
using WebsiteMonitor.Modules.Infrastructure.Extensions;

namespace WebsiteMonitor.Extensions;

public static class ModuleRegistrationExtensions
{
    public static IServiceCollection AddApplicationModules(this IServiceCollection services , IConfiguration  configuration)
    {
        services.AddAuthenticationModule();
        services.AddMonitoringModule();
        services.AddNotificationsModule();
        services.AddInfrastructure(configuration);
        return services;
    }
}
