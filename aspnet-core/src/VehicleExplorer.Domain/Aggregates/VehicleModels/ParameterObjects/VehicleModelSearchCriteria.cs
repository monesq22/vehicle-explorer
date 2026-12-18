using VehicleExplorer.Domain.Aggregates.VehicleModels.ValueObjects;
using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Domain.Aggregates.VehicleModels.ParameterObjects
{
    /// <summary>
    /// Everything needed to look up models: make + model year, and optionally a vehicle type.
    /// Built once and validated, so the queries layer never receives an invalid combination.
    /// </summary>
    public sealed class VehicleModelSearchCriteria : ValueObject
    {
        public int MakeId { get; }
        public ModelYear Year { get; }
        public string? VehicleTypeName { get; }

        public bool HasVehicleType => VehicleTypeName is not null;

        private VehicleModelSearchCriteria(int makeId, ModelYear year, string? vehicleTypeName)
        {
            MakeId = makeId;
            Year = year;
            VehicleTypeName = vehicleTypeName;
        }

        public static VehicleModelSearchCriteria Create(int makeId, ModelYear year, string? vehicleTypeName)
        {
            if (makeId <= 0)
                throw new BusinessException(VehicleExplorerExceptionsCodes.InvalidMakeId, "Make id must be greater than zero.");

            var typeName = string.IsNullOrWhiteSpace(vehicleTypeName) ? null : vehicleTypeName.Trim();

            if (typeName?.Length > VehicleExplorerConsts.VehicleTypeNameMaxLength)
            {
                throw new BusinessException(
                    VehicleExplorerExceptionsCodes.InvalidVehicleTypeName,
                    $"Vehicle type cannot be longer than {VehicleExplorerConsts.VehicleTypeNameMaxLength} characters.");
            }

            return new VehicleModelSearchCriteria(makeId, year, typeName);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return MakeId;
            yield return Year;
            yield return VehicleTypeName?.ToUpperInvariant();
        }
    }
}
