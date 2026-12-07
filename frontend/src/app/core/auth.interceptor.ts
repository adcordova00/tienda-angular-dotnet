import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { API_URL } from './api.config';
import { AuthService } from './auth.service';

const SAFE_METHODS = ['GET', 'HEAD', 'OPTIONS'];

function readCookie(name: string): string | null {
  const match = document.cookie.split('; ').find((c) => c.startsWith(`${name}=`));
  return match ? decodeURIComponent(match.split('=')[1]) : null;
}

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.startsWith(API_URL)) return next(req);

  const auth = inject(AuthService);
  const router = inject(Router);

  let request = req.clone({ withCredentials: true });

  if (!SAFE_METHODS.includes(req.method)) {
    const xsrf = readCookie('XSRF-TOKEN');
    if (xsrf) request = request.clone({ setHeaders: { 'X-XSRF-TOKEN': xsrf } });
  }

  return next(request).pipe(
    catchError((error: HttpErrorResponse) => {
      const handledByCaller = ['/auth/login', '/auth/validate'].some((p) => req.url.endsWith(p));
      if (error.status === 401 && !handledByCaller) {
        auth.clearUser();
        router.navigate(['/login'], { queryParams: { expired: 1 } });
      }
      return throwError(() => error);
    }),
  );
};
