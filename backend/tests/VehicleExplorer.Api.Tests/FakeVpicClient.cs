using VehicleExplorer.Api.Vpic;

namespace VehicleExplorer.Api.Tests;

/// <summary>In-memory stand-in for vPIC so tests never hit the network.</summary>
public sealed class FakeVpicClient : IVpicClient
{
    public int MakesCalls { get; private set; }
    public bool Fail { get; set; }
    public (int MakeId, int Year, string? VehicleType)? LastModelsQuery { get; private set; }

    public List<VpicMake> Makes { get; } =
    [
        new(474, "HONDA"),
        new(448, "TOYOTA"),
        new(9999, "SHONDA TRAILERS"),
        new(1, "  "),
    ];

    public Task<IReadOnlyList<VpicMake>> GetAllMakesAsync(CancellationToken ct)
    {
        MakesCalls++;
        ThrowIfFailing();
        return Task.FromResult<IReadOnlyList<VpicMake>>(Makes);
    }

    public Task<IReadOnlyList<VpicVehicleType>> GetVehicleTypesForMakeAsync(int makeId, CancellationToken ct)
    {
        ThrowIfFailing();
        IReadOnlyList<VpicVehicleType> types =
        [
            new(3, "Truck"),
            new(2, "Passenger Car"),
            new(2, "Passenger Car"),
        ];
        return Task.FromResult(types);
    }

    public Task<IReadOnlyList<VpicModel>> GetModelsAsync(int makeId, int year, string? vehicleType, CancellationToken ct)
    {
        ThrowIfFailing();
        LastModelsQuery = (makeId, year, vehicleType);
        IReadOnlyList<VpicModel> models =
        [
            new(1863, "Civic", "Passenger Car"),
            new(1861, "Accord", "Passenger Car"),
            new(0, null, null),
        ];
        return Task.FromResult(models);
    }

    private void ThrowIfFailing()
    {
        if (Fail)
        {
            throw new VpicUnavailableException("vPIC is down", new HttpRequestException());
        }
    }
}
