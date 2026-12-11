
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';

interface JwtPayload {
  exp?: number;
  role?: string | string[];
  roles?: string | string[];
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'?: string | string[];
}

export const authGuard: CanActivateFn = () => {
  const router = inject(Router);
  const token = localStorage.getItem('token');

  if (!token) {
    return router.createUrlTree(['/login']);
  }

  try {
    const decoded = jwtDecode<JwtPayload>(token);

    if (!decoded.exp || decoded.exp * 1000 <= Date.now()) {
      localStorage.removeItem('token');
      localStorage.removeItem('role');
      return router.createUrlTree(['/login']);
    }

    const role =
      decoded.role ??
      decoded.roles ??
      decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

    const roles = Array.isArray(role) ? role : role ? [role] : [];

    const isAdmin = roles.some(
      value => value.toLowerCase() === 'admin'
    );

    if (!isAdmin) {
      return router.createUrlTree(['/home']);
    }

    return true;

  } catch {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    return router.createUrlTree(['/login']);
  }
};
