using Microsoft.Extensions.DependencyInjection;
using VehicleExplorer.Application.Contracts.Makes;
using VehicleExplorer.Application.Contracts.VehicleModels;
using VehicleExplorer.Application.Contracts.VehicleTypes;
using VehicleExplorer.Application.Makes;
using VehicleExplorer.Application.VehicleModels;
using VehicleExplorer.Application.VehicleTypes;

namespace VehicleExplorer.Application
{
    /// <summary>
    /// Registers the application services. Each layer has its own module so the host only wires modules together.
    /// </summary>
    public static class VehicleExplorerApplicationModule
    {
        public static IServiceCollection AddVehicleExplorerApplication(this IServiceCollection services)
        {
            services.AddScoped<IMakeAppService, MakeAppService>();
            services.AddScoped<IVehicleTypeAppService, VehicleTypeAppService>();
            services.AddScoped<IVehicleModelAppService, VehicleModelAppService>();

            return services;
        }
    }
}
