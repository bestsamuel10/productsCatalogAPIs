
using ProductCatalog.Api.Documentation;
using ProductCatalog.Api.Observability.HealthChecks;
using ProductCatalog.Api.Observability.Metrics;
using ProductCatalog.Api.Observability.Monitoring;
using ProductCatalog.Infrastructure;
using ProductCatalog.Infrastructure.Persistence;
using Production_Grade_C__Web_API.ProductCatalog.Api.Filters;
using Production_Grade_C_Web_API.Security;
using Microsoft.EntityFrameworkCore; 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

builder.Services.AddPrometheusMetrics();


// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerDocumentation();

// Authentication & Authorization
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

// Health checks
builder.Services.AddApiHealthChecks();

// Metrics & Monitoring
builder.Services.AddPrometheusMetrics();
builder.Services.AddOpenTelemetryTracing();

// Caching
builder.Services.AddMemoryCache();

// Hangfire (background jobs)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddHangfire(x => x.UseSqlServerStorage(connectionString));
builder.Services.AddHangfireServer();

// API Versioning
builder.Services.AddApiVersioningSupport();

// EF Core DbContext
builder.Services.AddDbContext<ProductCatalogDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Catalog API v1");
        c.RoutePrefix = string.Empty; // Swagger at root URL
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");
app.UseHangfireDashboard();

app.Run();
