import { Routes } from '@angular/router';
import { Permissions } from './core/constants/permissions';
import { authGuard } from './core/guards/auth.guard';
import { guestGuard } from './core/guards/guest.guard';
import { permissionGuard } from './core/guards/permission.guard';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/login/login-page').then((m) => m.LoginPage)
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/register/register-page').then((m) => m.RegisterPage)
  },
  {
    path: 'confirm-email',
    loadComponent: () => import('./pages/confirm-email/confirm-email-page').then((m) => m.ConfirmEmailPage)
  },
  {
    path: 'resend-confirmation',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/resend-confirmation/resend-confirmation-page').then((m) => m.ResendConfirmationPage)
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/shell').then((m) => m.Shell),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./pages/dashboard/dashboard-page').then((m) => m.DashboardPage)
      },
      {
        path: 'map',
        canActivate: [permissionGuard(Permissions.locationView)],
        loadComponent: () => import('./pages/map/map-page').then((m) => m.MapPage)
      },
      {
        path: 'users',
        canActivate: [permissionGuard(Permissions.usersView)],
        loadComponent: () => import('./pages/users/users-page').then((m) => m.UsersPage)
      },
      {
        path: 'roles',
        canActivate: [permissionGuard(Permissions.rolesView)],
        loadComponent: () => import('./pages/roles/roles-page').then((m) => m.RolesPage)
      },
      {
        path: 'profile',
        canActivate: [permissionGuard(Permissions.profileView)],
        loadComponent: () => import('./pages/profile/profile-page').then((m) => m.ProfilePage)
      }
    ]
  },
  {
    path: '**',
    loadComponent: () => import('./pages/not-found/not-found-page').then((m) => m.NotFoundPage)
  }
];
