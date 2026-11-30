export type TransportMode = 'Car' | 'Motorcycle' | 'PublicTransit';

export interface Coordinate {
  latitude: number;
  longitude: number;
}

export interface Place extends Coordinate {
  label: string;
}

export interface RouteResult {
  distanceMeters: number;
  durationSeconds: number;
  geometry: Coordinate[];
  mode: TransportMode;
}

export interface TransportModeOption {
  mode: TransportMode;
  supported: boolean;
}

export interface AddressLookup {
  postalCode: string;
  street: string;
  neighborhood: string;
  city: string;
  state: string;
  country: string;
  latitude: number | null;
  longitude: number | null;
}

export interface StateOption {
  code: string;
  acronym: string;
  name: string;
}

export interface MunicipalityOption {
  code: string;
  name: string;
}
