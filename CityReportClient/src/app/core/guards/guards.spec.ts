import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router, UrlTree } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { AuthService } from '../services/auth.service';
import { authGuard } from './auth.guard';
import { guestGuard } from './guest.guard';
import { permissionGuard } from './permission.guard';

describe('route guards', () => {
  const loginTree = { redirect: '/login' } as unknown as UrlTree;
  const homeTree = { redirect: '/' } as unknown as UrlTree;
  const token = signal<string | null>(null);
  const user = signal<{ permissions: string[] } | null>(null);
  const loadProfile = vi.fn();
  const clearSession = vi.fn();
  const hasPermission = vi.fn();

  beforeEach(() => {
    token.set(null);
    user.set(null);
    loadProfile.mockReset();
    clearSession.mockReset();
    hasPermission.mockReset();
    TestBed.configureTestingModule({
      providers: [
        {
          provide: AuthService,
          useValue: { token, user, isAuthenticated: () => token() !== null, loadProfile, clearSession, hasPermission }
        },
        { provide: Router, useValue: { createUrlTree: (commands: string[]) => (commands[0] === '/login' ? loginTree : homeTree) } }
      ]
    });
  });

  const run = (guard: () => unknown) => TestBed.runInInjectionContext(guard as () => unknown);

  it('authGuard redirects anonymous visitors to login', () => {
    expect(run(() => authGuard({} as never, {} as never))).toBe(loginTree);
  });

  it('authGuard allows a loaded session', () => {
    token.set('jwt');
    user.set({ permissions: [] });

    expect(run(() => authGuard({} as never, {} as never))).toBe(true);
  });

  it('authGuard loads the profile when only the token exists', async () => {
    token.set('jwt');
    loadProfile.mockReturnValue(of({}));

    const result = run(() => authGuard({} as never, {} as never)) as ReturnType<typeof of>;

    await expect(new Promise((resolve) => result.subscribe(resolve))).resolves.toBe(true);
  });

  it('authGuard clears the session when the profile cannot be loaded', async () => {
    token.set('jwt');
    loadProfile.mockReturnValue(throwError(() => new Error('401')));

    const result = run(() => authGuard({} as never, {} as never)) as ReturnType<typeof of>;

    await expect(new Promise((resolve) => result.subscribe(resolve))).resolves.toBe(loginTree);
    expect(clearSession).toHaveBeenCalled();
  });

  it('guestGuard sends authenticated users home', () => {
    token.set('jwt');

    expect(run(() => guestGuard({} as never, {} as never))).toBe(homeTree);
  });

  it('guestGuard lets anonymous users through', () => {
    expect(run(() => guestGuard({} as never, {} as never))).toBe(true);
  });

  it('permissionGuard checks the requested permission', () => {
    hasPermission.mockImplementation((permission: string) => permission === 'Users.View');

    expect(run(() => permissionGuard('Users.View')({} as never, {} as never))).toBe(true);
    expect(run(() => permissionGuard('Roles.View')({} as never, {} as never))).toBe(homeTree);
  });
});
