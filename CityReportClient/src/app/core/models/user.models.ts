export type UserStatus = 'Active' | 'Inactive';

export interface Address {
  postalCode: string;
  street: string;
  number: string;
  complement: string | null;
  neighborhood: string;
  city: string;
  state: string;
  country: string;
  ibgeStateCode: string | null;
  ibgeMunicipalityCode: string | null;
  latitude: number | null;
  longitude: number | null;
}

export interface User {
  id: string;
  email: string;
  displayName: string;
  dateOfBirth: string | null;
  phoneNumber: string | null;
  profilePictureUrl: string | null;
  status: UserStatus;
  emailConfirmed: boolean;
  createdAtUtc: string;
  updatedAtUtc: string;
  termsAcceptedAt: string | null;
  privacyPolicyAcceptedAt: string | null;
  roles: string[];
  permissions: string[];
  address: Address | null;
}
