import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth.service';

export const unauthorizedInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);

  return next(request).pipe(
    catchError((error: unknown) => {
      const isAuthEndpoint = request.url.startsWith(`${environment.apiUrl}/auth/login`);
      if (error instanceof HttpErrorResponse && error.status === 401 && auth.isAuthenticated() && !isAuthEndpoint) {
        auth.logout();
      }

      return throwError(() => error);
    })
  );
};
