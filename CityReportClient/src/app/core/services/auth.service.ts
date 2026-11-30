import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse, RegisterRequest, UpdateProfileRequest } from '../models/auth.models';
import { User } from '../models/user.models';
import { TokenStorage } from './token-storage';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly storage = inject(TokenStorage);
  private readonly baseUrl = `${environment.apiUrl}/auth`;

  readonly token = signal<string | null>(this.storage.read());
  readonly user = signal<User | null>(null);
  readonly isAuthenticated = computed(() => this.token() !== null);
  readonly isAdmin = computed(() => this.user()?.roles.includes('Admin') ?? false);

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.baseUrl}/login`, request).pipe(
      tap((response) => {
        this.storage.write(response.accessToken, response.expiresAtUtc);
        this.token.set(response.accessToken);
        this.user.set(response.user);
      })
    );
  }

  register(request: RegisterRequest): Observable<{ email: string }> {
    return this.http.post<{ email: string }>(`${this.baseUrl}/register`, request);
  }

  confirmEmail(userId: string, token: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/confirm-email`, { userId, token });
  }

  resendConfirmation(email: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/resend-confirmation`, { email });
  }

  loadProfile(): Observable<User> {
    return this.http.get<User>(`${this.baseUrl}/me`).pipe(tap((user) => this.user.set(user)));
  }

  updateProfile(request: UpdateProfileRequest): Observable<User> {
    return this.http.put<User>(`${this.baseUrl}/me`, request).pipe(tap((user) => this.user.set(user)));
  }

  hasPermission(permission: string): boolean {
    return this.user()?.permissions.includes(permission) ?? false;
  }

  clearSession(): void {
    this.storage.clear();
    this.token.set(null);
    this.user.set(null);
  }

  logout(): void {
    this.clearSession();
    void this.router.navigate(['/login']);
  }
}
