import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Make, ModelsResponse, VehicleType } from './vehicle.models';

/** Talks to our own .NET API only; the browser never calls vPIC directly. */
@Injectable({ providedIn: 'root' })
export class VehicleApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/makes';

  searchMakes(search: string, limit = 20): Observable<Make[]> {
    const params = new HttpParams().set('search', search).set('limit', limit);
    return this.http.get<Make[]>(this.baseUrl, { params });
  }

  getVehicleTypes(makeId: number): Observable<VehicleType[]> {
    return this.http.get<VehicleType[]>(`${this.baseUrl}/${makeId}/vehicle-types`);
  }

  getModels(makeId: number, year: number, vehicleType?: string | null): Observable<ModelsResponse> {
    let params = new HttpParams().set('year', year);
    if (vehicleType) {
      params = params.set('vehicleType', vehicleType);
    }
    return this.http.get<ModelsResponse>(`${this.baseUrl}/${makeId}/models`, { params });
  }
}
