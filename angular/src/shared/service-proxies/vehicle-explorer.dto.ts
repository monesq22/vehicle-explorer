export interface ListResultDto<T> {
  items: T[];
}

export interface MakeDto {
  id: number;
  name: string;
}

export interface VehicleTypeDto {
  id: number;
  name: string;
}

export interface VehicleModelDto {
  id: number;
  name: string;
  vehicleType: string | null;
}

export interface VehicleModelsResultDto extends ListResultDto<VehicleModelDto> {
  makeId: number;
  year: number;
  vehicleType: string | null;
  totalCount: number;
}
