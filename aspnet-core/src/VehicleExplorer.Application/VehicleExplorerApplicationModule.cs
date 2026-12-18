using Microsoft.Extensions.DependencyInjection;
using VehicleExplorer.Application.Contracts.Makes;
using VehicleExplorer.Application.Contracts.VehicleModels;
using VehicleExplorer.Application.Contracts.VehicleTypes;
using VehicleExplorer.Application.Makes;
using VehicleExplorer.Application.VehicleModels;
using VehicleExplorer.Application.VehicleTypes;

namespace VehicleExplorer.Application
{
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
