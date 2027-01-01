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
            services.Configure<MongoDbSettings>(
                configuration.GetSection("MongoDbSettings"));
            services.AddSingleton<IMongoClient>(serviceProvider =>
            {
                var settings = serviceProvider
                    .GetRequiredService<IOptions<MongoDbSettings>>()
                    .Value;

                return new MongoClient(settings.ConnectionString);
            });
            services.AddSingleton<MongoDbContext>();
            return services;
        }
    }
}
