using Microsoft.Extensions.DependencyInjection;
using ProductCatalog.Infrastructure.Persistence;

namespace ProductCatalog.Api.Observability.HealthChecks
{
    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddApiHealthChecks(this IServiceCollection services)
        {
            services.AddHealthChecks()
                .AddDbContextCheck<ProductCatalogDbContext>();

            return services;
        }
    }
}
