import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = () => {
  const router = inject(Router);
  const auth = inject(AuthService);
  const hadSession = auth.isLoggedIn();

  return auth
    .validateSession()
    .pipe(map((valid) => (valid ? true : router.createUrlTree(['/login'], hadSession ? { queryParams: { expired: 1 } } : {}))));
};
