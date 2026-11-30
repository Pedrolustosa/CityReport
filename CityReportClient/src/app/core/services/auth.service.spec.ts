import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { environment } from '../../../environments/environment';
import { User } from '../models/user.models';
import { AuthService } from './auth.service';

function createUser(overrides: Partial<User> = {}): User {
  return {
    id: '1',
    email: 'person@example.com',
    displayName: 'Person',
    dateOfBirth: null,
    phoneNumber: null,
    profilePictureUrl: null,
    status: 'Active',
    emailConfirmed: true,
    createdAtUtc: '2026-01-01T00:00:00Z',
    updatedAtUtc: '2026-01-01T00:00:00Z',
    termsAcceptedAt: null,
    privacyPolicyAcceptedAt: null,
    roles: ['User'],
    permissions: ['Profile.View'],
    address: null,
    ...overrides
  };
}

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;
  let navigate: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    localStorage.clear();
    navigate = vi.fn().mockResolvedValue(true);
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: Router, useValue: { navigate } }]
    });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('stores the token and user after a successful login', () => {
    service.login({ email: 'person@example.com', password: 'secret' }).subscribe();

    const request = http.expectOne(`${environment.apiUrl}/auth/login`);
    expect(request.request.method).toBe('POST');
    request.flush({ accessToken: 'jwt', expiresAtUtc: '2999-01-01T00:00:00Z', user: createUser() });

    expect(service.isAuthenticated()).toBe(true);
    expect(service.token()).toBe('jwt');
    expect(service.user()?.email).toBe('person@example.com');
    expect(localStorage.getItem('cityreport.token')).toBe('jwt');
  });

  it('reports admin only when the user holds the Admin role', () => {
    service.user.set(createUser({ roles: ['Admin'] }));
    expect(service.isAdmin()).toBe(true);

    service.user.set(createUser());
    expect(service.isAdmin()).toBe(false);
  });

  it('checks permissions against the loaded user', () => {
    service.user.set(createUser({ permissions: ['Location.View'] }));

    expect(service.hasPermission('Location.View')).toBe(true);
    expect(service.hasPermission('Users.View')).toBe(false);
  });

  it('clears the session and redirects to login on logout', () => {
    service.user.set(createUser());
    service.token.set('jwt');
    localStorage.setItem('cityreport.token', 'jwt');

    service.logout();

    expect(service.isAuthenticated()).toBe(false);
    expect(service.user()).toBeNull();
    expect(localStorage.getItem('cityreport.token')).toBeNull();
    expect(navigate).toHaveBeenCalledWith(['/login']);
  });

  it('updates the cached user after saving the profile', () => {
    service
      .updateProfile({ displayName: 'New Name', dateOfBirth: null, phoneNumber: null, profilePictureUrl: null, address: null })
      .subscribe();

    http.expectOne(`${environment.apiUrl}/auth/me`).flush(createUser({ displayName: 'New Name' }));

    expect(service.user()?.displayName).toBe('New Name');
  });
});
