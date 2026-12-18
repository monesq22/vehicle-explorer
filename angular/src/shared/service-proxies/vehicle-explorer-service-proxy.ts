import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { AppConsts } from '@shared/AppConsts';
import { Observable } from 'rxjs';
import { ListResultDto, MakeDto, VehicleModelsResultDto, VehicleTypeDto } from './vehicle-explorer.dto';

/** Calls our .NET API only; the browser never talks to vPIC directly. */
@Injectable({ providedIn: 'root' })
export class VehicleExplorerServiceProxy {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${AppConsts.remoteServiceBaseUrl}/api/makes`;

  getMakes(search: string, maxResultCount = AppConsts.makeSearchMaxResultCount): Observable<ListResultDto<MakeDto>> {
    const params = new HttpParams().set('search', search).set('maxResultCount', maxResultCount);
    return this.http.get<ListResultDto<MakeDto>>(this.baseUrl, { params });
  }

  getVehicleTypes(makeId: number): Observable<ListResultDto<VehicleTypeDto>> {
    return this.http.get<ListResultDto<VehicleTypeDto>>(`${this.baseUrl}/${makeId}/vehicle-types`);
  }

  getVehicleModels(makeId: number, year: number, vehicleType?: string | null): Observable<VehicleModelsResultDto> {
    let params = new HttpParams().set('year', year);
    if (vehicleType) {
      params = params.set('vehicleType', vehicleType);
    }
    return this.http.get<VehicleModelsResultDto>(`${this.baseUrl}/${makeId}/models`, { params });
  }
}
