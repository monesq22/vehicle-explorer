using VehicleExplorer.Domain.Aggregates.Makes;
using VehicleExplorer.Domain.Aggregates.VehicleModels;
using VehicleExplorer.Domain.Aggregates.VehicleTypes;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic.Models;

namespace VehicleExplorer.Infrastructure.ExternalServices.Vpic
{
    internal static class VpicMapper
    {
        public static IReadOnlyList<Make> ToMakes(IEnumerable<VpicMakeItem> items) =>
            items
                .Where(item => item.MakeId > 0 && !string.IsNullOrWhiteSpace(item.MakeName))
                .Select(item => Make.Create(item.MakeId, item.MakeName!))
                .DistinctBy(make => make.Id)
                .ToList();

        public static IReadOnlyList<VehicleType> ToVehicleTypes(IEnumerable<VpicVehicleTypeItem> items) =>
            items
                .Where(item => item.VehicleTypeId > 0 && !string.IsNullOrWhiteSpace(item.VehicleTypeName))
                .Select(item => VehicleType.Create(item.VehicleTypeId, item.VehicleTypeName!))
                .DistinctBy(type => type.Id)
                .ToList();

        public static IReadOnlyList<VehicleModel> ToVehicleModels(int makeId, IEnumerable<VpicModelItem> items) =>
            items
                .Where(item => item.ModelId > 0 && !string.IsNullOrWhiteSpace(item.ModelName))
                .Select(item => VehicleModel.Create(item.ModelId, makeId, item.ModelName!, item.VehicleTypeName))
                .DistinctBy(model => model.Id)
                .ToList();
    }
}
