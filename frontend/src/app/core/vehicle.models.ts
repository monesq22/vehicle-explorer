// Mirrors the DTOs returned by the .NET API (backend/src/VehicleExplorer.Api/Contracts).

export interface Make {
  id: number;
  name: string;
}

export interface VehicleType {
  id: number;
  name: string;
}

export interface VehicleModel {
  id: number;
  name: string;
  vehicleType: string | null;
}

export interface ModelsResponse {
  makeId: number;
  year: number;
  vehicleType: string | null;
  count: number;
  models: VehicleModel[];
}
