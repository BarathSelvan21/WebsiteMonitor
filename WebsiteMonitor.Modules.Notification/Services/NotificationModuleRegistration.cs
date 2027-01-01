using Microsoft.Extensions.DependencyInjection;

namespace WebsiteMonitor.Modules.Notification.Services;

public static class NotificationModuleRegistration
{
    public static IServiceCollection AddNotificationModule(this IServiceCollection services)
    {
        return services;
    }
}
