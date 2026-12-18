using VehicleExplorer.Application.Shared.Exceptions;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic.Models;

namespace VehicleExplorer.Tests.Fakes
{
    /// <summary>
    /// In-memory vPIC so tests never touch the network. Includes some dirty rows on purpose.
    /// </summary>
    public class FakeVpicApiClient : IVpicApiClient
    {
        public int GetAllMakesCallCount { get; private set; }
        public bool IsDown { get; set; }
        public string? LastVehicleTypeRequested { get; private set; }

        public async Task<IReadOnlyList<VpicMakeItem>> GetAllMakesAsync(CancellationToken cancellationToken)
        {
            GetAllMakesCallCount++;
            await Task.Delay(10, cancellationToken); // lets concurrent callers overlap
            ThrowIfDown();

            return new List<VpicMakeItem>
            {
                new() { MakeId = 474, MakeName = "HONDA" },
                new() { MakeId = 448, MakeName = "TOYOTA" },
                new() { MakeId = 9999, MakeName = "SHONDA TRAILERS" },
                new() { MakeId = 0, MakeName = "NO ID" },
                new() { MakeId = 5, MakeName = "  " },
            };
        }

        public Task<IReadOnlyList<VpicVehicleTypeItem>> GetVehicleTypesForMakeIdAsync(int makeId, CancellationToken cancellationToken)
        {
            ThrowIfDown();

            IReadOnlyList<VpicVehicleTypeItem> result = new List<VpicVehicleTypeItem>
            {
                new() { VehicleTypeId = 3, VehicleTypeName = "Truck" },
                new() { VehicleTypeId = 2, VehicleTypeName = "Passenger Car" },
                new() { VehicleTypeId = 2, VehicleTypeName = "Passenger Car" },
            };
            return Task.FromResult(result);
        }

        public Task<IReadOnlyList<VpicModelItem>> GetModelsForMakeIdYearAsync(int makeId, int modelYear, string? vehicleType, CancellationToken cancellationToken)
        {
            ThrowIfDown();
            LastVehicleTypeRequested = vehicleType;

            IReadOnlyList<VpicModelItem> result = new List<VpicModelItem>
            {
                new() { MakeId = makeId, ModelId = 1863, ModelName = "Civic", VehicleTypeName = vehicleType },
                new() { MakeId = makeId, ModelId = 1861, ModelName = "Accord", VehicleTypeName = vehicleType },
                new() { MakeId = makeId, ModelId = 7, ModelName = null },
            };
            return Task.FromResult(result);
        }

        private void ThrowIfDown()
        {
            if (IsDown)
                throw new ExternalServiceUnavailableException("NHTSA vPIC", new HttpRequestException("down"));
        }
    }
}
