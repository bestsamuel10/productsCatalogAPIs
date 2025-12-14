using Prometheus;
using Microsoft.AspNetCore.Builder;

namespace ProductCatalog.Api.Observability.Metrics
{
    public static class PrometheusMetrics
    {
        public static void UsePrometheusMetrics(this WebApplication app)
        {
            app.UseHttpMetrics();   // Collects request duration, status codes, etc.
            app.MapMetrics();       // Exposes metrics at /metrics endpoint
        }
    }
}
