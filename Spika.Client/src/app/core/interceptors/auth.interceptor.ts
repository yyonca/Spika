import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();

  const request = token
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;

  return next(request).pipe(
    catchError((err: unknown) => {
      // Oturum süresi dolduysa girişe yönlendir; giriş/kayıt isteklerinin kendi 401'leri formda gösterilir
      if (err instanceof HttpErrorResponse && err.status === 401 && token && !req.url.includes('/auth/')) {
        authService.logout();
      }
      return throwError(() => err);
    })
  );
};
