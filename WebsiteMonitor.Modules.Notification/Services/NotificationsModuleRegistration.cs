using Microsoft.Extensions.DependencyInjection;

namespace WebsiteMonitor.Modules.Notification.Services;

public static class NotificationsModuleRegistration
{
    public static IServiceCollection AddNotificationsModule(this IServiceCollection services)
    {
        return services;
    }
}
