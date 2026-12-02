import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import type { UserRole } from '../../domain/models/auth';
import { AuthSession } from './auth-session';

export function requireRole(requiredRole: UserRole): CanActivateFn {
  return () => {
    const session = inject(AuthSession);
    const router = inject(Router);

    if (session.hasRole(requiredRole)) return true;

    if (session.hasRole('Administrator')) {
      return router.parseUrl('/secret-santa/admin/dashboard');
    } else if (session.hasRole('Employee')) {
      return router.parseUrl('/secret-santa/employee/dashboard');
    } else {
      return router.parseUrl('/secret-santa/login');
    }
  };
}