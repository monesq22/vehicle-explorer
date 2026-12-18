using System.Text.Json.Serialization;

namespace VehicleExplorer.Api.Vpic;

// Raw shapes returned by the NHTSA vPIC API. They stay inside the Vpic namespace;
// the rest of the app works with the DTOs in Contracts/.

public sealed record VpicEnvelope<T>(
    [property: JsonPropertyName("Count")] int Count,
    [property: JsonPropertyName("Message")] string? Message,
    [property: JsonPropertyName("Results")] IReadOnlyList<T>? Results);

public sealed record VpicMake(
    [property: JsonPropertyName("Make_ID")] int MakeId,
    [property: JsonPropertyName("Make_Name")] string? MakeName);

public sealed record VpicVehicleType(
    [property: JsonPropertyName("VehicleTypeId")] int VehicleTypeId,
    [property: JsonPropertyName("VehicleTypeName")] string? VehicleTypeName);

public sealed record VpicModel(
    [property: JsonPropertyName("Model_ID")] int ModelId,
    [property: JsonPropertyName("Model_Name")] string? ModelName,
    [property: JsonPropertyName("VehicleTypeName")] string? VehicleTypeName);
