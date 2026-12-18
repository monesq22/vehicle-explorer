namespace VehicleExplorer.Api.Contracts;

// What the API returns to the frontend: clean names, camelCase JSON, no vPIC field names.

public sealed record MakeDto(int Id, string Name);

public sealed record VehicleTypeDto(int Id, string Name);

public sealed record ModelDto(int Id, string Name, string? VehicleType);

public sealed record ModelsResponse(int MakeId, int Year, string? VehicleType, int Count, IReadOnlyList<ModelDto> Models);
