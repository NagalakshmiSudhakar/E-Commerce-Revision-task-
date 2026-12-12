import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { describe, expect, it } from 'vitest';
import { Auth } from '../services/auth';
import { authGuard } from './auth-guard';

describe('authGuard', () => {
  let authenticated: boolean;
  let roles: string[];

  beforeEach(() => {
    authenticated = true;
    roles = [];
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        {
          provide: Auth,
          useValue: {
            isAuthenticated: () => authenticated,
            hasRole: (role: string) => roles.includes(role),
          },
        },
      ],
    });
  });

  function checkGuard(requiredRoles: string[] = []) {
    const router = TestBed.inject(Router);
    const route = router.routerState.snapshot.root;
    Object.defineProperty(route, 'data', { value: { roles: requiredRoles } });
    return TestBed.runInInjectionContext(() =>
      authGuard(route, router.routerState.snapshot),
    );
  }

  it('redirects unauthenticated visitors to login', () => {
    authenticated = false;
    const result = checkGuard();

    expect(result instanceof Object && result.toString()).toContain('/login');
  });

  it('allows authenticated users with the required role', () => {
    roles = ['Admin'];
    expect(checkGuard(['Admin'])).toBe(true);
  });

  it('redirects authenticated users without the required role', () => {
    roles = ['Customer'];
    const result = checkGuard(['Admin']);

    expect(result instanceof Object && result.toString()).toContain('/home');
  });
});
