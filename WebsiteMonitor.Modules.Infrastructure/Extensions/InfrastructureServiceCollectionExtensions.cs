using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using WebsiteMonitor.Modules.Infrastructure.Configuration;
using MongoDB.Driver;
using Microsoft.Extensions.Options;
namespace WebsiteMonitor.Modules.Infrastructure.Extensions
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<MongoDbSettings>()
                .Bind(configuration.GetSection("MongoDbSettings"))
                .Validate(s => !string.IsNullOrWhiteSpace(s.ConnectionString), "MongoDB connection string is missing")
                .Validate(s => !string.IsNullOrWhiteSpace(s.DatabaseName), "MongoDB database name is missing")
                .ValidateOnStart();
            services.AddSingleton<IMongoClient>(serviceProvider =>
            {
                var settings = serviceProvider
                    .GetRequiredService<IOptions<MongoDbSettings>>()
                    .Value;

                return new MongoClient(settings.ConnectionString);
            });
            services.AddSingleton<MongoDbContext>();
            services.AddHealthChecks().AddCheck<MongoDbHealthCheck>("mongodb");
            return services;
        }
    }
}
