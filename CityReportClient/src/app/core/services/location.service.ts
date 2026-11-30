import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AddressLookup,
  Coordinate,
  MunicipalityOption,
  Place,
  RouteResult,
  StateOption,
  TransportMode,
  TransportModeOption
} from '../models/location.models';

@Injectable({ providedIn: 'root' })
export class LocationService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/location`;

  postalCode(postalCode: string): Observable<AddressLookup> {
    return this.http.get<AddressLookup>(`${this.baseUrl}/cep/${encodeURIComponent(postalCode)}`);
  }

  states(): Observable<StateOption[]> {
    return this.http.get<StateOption[]>(`${this.baseUrl}/states`);
  }

  municipalities(stateAcronym: string): Observable<MunicipalityOption[]> {
    return this.http.get<MunicipalityOption[]>(`${this.baseUrl}/states/${encodeURIComponent(stateAcronym)}/municipalities`);
  }

  geocode(query: string, limit = 5): Observable<Place[]> {
    return this.http.post<Place[]>(`${this.baseUrl}/geocode`, { query, limit });
  }

  reverseGeocode(coordinate: Coordinate): Observable<Place> {
    return this.http.post<Place>(`${this.baseUrl}/reverse-geocode`, coordinate);
  }

  route(origin: Coordinate, destination: Coordinate, mode: TransportMode): Observable<RouteResult> {
    return this.http.post<RouteResult>(`${this.baseUrl}/routes`, { origin, destination, mode });
  }

  transportModes(): Observable<TransportModeOption[]> {
    return this.http.get<TransportModeOption[]>(`${this.baseUrl}/transport-modes`);
  }
}
