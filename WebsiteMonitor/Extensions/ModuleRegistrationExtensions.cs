using Microsoft.Extensions.DependencyInjection;
using WebsiteMonitor.Modules.Authentication.Services;
using WebsiteMonitor.Modules.Monitoring.Services;
using WebsiteMonitor.Modules.Notification.Services;

namespace WebsiteMonitor.Extensions;

public static class ModuleRegistrationExtensions
{
    public static IServiceCollection AddApplicationModules(this IServiceCollection services)
    {
        services.AddAuthenticationModule();
        services.AddMonitoringModule();
        services.AddNotificationsModule();

        return services;
    }
}
