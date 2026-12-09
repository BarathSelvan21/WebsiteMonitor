using Microsoft.Extensions.DependencyInjection;

namespace WebsiteMonitor.Modules.Authentication.Services;

public static class AuthenticationModuleRegistration
{
    public static IServiceCollection AddAuthenticationModule(this IServiceCollection services)
    {
        return services;
    }
}
