using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using VehicleExplorer.Application.Makes;
using VehicleExplorer.Application.VehicleModels;
using VehicleExplorer.Application.VehicleTypes;
using VehicleExplorer.Domain.SeedWork;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;
using VehicleExplorer.Infrastructure.Queries;
using VehicleExplorer.Infrastructure.Queries.Caching;
using VehicleExplorer.Infrastructure.Shared;

namespace VehicleExplorer.Infrastructure
{
    public static class VehicleExplorerInfrastructureModule
    {
        public static IServiceCollection AddVehicleExplorerInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var vpicSection = configuration.GetSection(VpicOptions.SectionName);
            var vpicOptions = vpicSection.Get<VpicOptions>() ?? new VpicOptions();

            services.Configure<VpicOptions>(vpicSection);
            services.AddMemoryCache();
            services.AddSingleton<IAppClock, SystemAppClock>();

            services
                .AddHttpClient<IVpicApiClient, VpicApiClient>(httpClient => httpClient.BaseAddress = new Uri(vpicOptions.BaseUrl))
                .AddStandardResilienceHandler(resilience =>
                {
                    // Retries + circuit breaker come from the standard handler; only the timeouts are tuned for vPIC.
                    resilience.AttemptTimeout.Timeout = vpicOptions.AttemptTimeout;
                    resilience.CircuitBreaker.SamplingDuration = vpicOptions.AttemptTimeout * 3;
                    resilience.TotalRequestTimeout.Timeout = vpicOptions.AttemptTimeout * 3;
                });

            // Queries talk to vPIC; the Cached* decorators are what the application layer receives.
            services.AddScoped<MakeQueries>();
            services.AddScoped<VehicleTypeQueries>();
            services.AddScoped<VehicleModelQueries>();

            services.AddScoped<IMakeQueries, CachedMakeQueries>();
            services.AddScoped<IVehicleTypeQueries, CachedVehicleTypeQueries>();
            services.AddScoped<IVehicleModelQueries, CachedVehicleModelQueries>();

            return services;
        }
    }
}
