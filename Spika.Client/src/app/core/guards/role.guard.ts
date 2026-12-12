import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const roleGuard: CanActivateFn = (route) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const user = authService.currentUser();

  if (!user) {
    return router.createUrlTree(['/giris']);
  }

  // Rota üzerinde tanımlanan yetkili rolleri kontrol et
  const allowedRoles = route.data['roles'] as string[] | undefined;
  if (allowedRoles && !allowedRoles.includes(user.role)) {
    return router.createUrlTree(['/giris']);
  }

  return true;
};
