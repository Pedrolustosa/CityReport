import { Address, User } from './user.models';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  expiresAtUtc: string;
  user: User;
}

export interface RegisterRequest {
  email: string;
  password: string;
  displayName: string;
  dateOfBirth: string | null;
  phoneNumber: string | null;
  acceptTerms: boolean;
  acceptPrivacyPolicy: boolean;
}

export interface UpdateProfileRequest {
  displayName: string;
  dateOfBirth: string | null;
  phoneNumber: string | null;
  profilePictureUrl: string | null;
  address: Address | null;
}
