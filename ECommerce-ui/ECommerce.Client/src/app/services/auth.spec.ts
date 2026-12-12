import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { Auth, API_BASE_URL, AuthResponse } from './auth';

function createToken(claims: object): string {
  return `header.${btoa(JSON.stringify(claims))}.signature`;
}

describe('Auth', () => {
  let service: Auth;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(Auth);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('posts login credentials and stores the returned token', () => {
    const response: AuthResponse = {
      userId: 3,
      name: 'Customer',
      email: 'customer@example.com',
      role: 'Customer',
      token: createToken({ exp: Math.floor(Date.now() / 1000) + 600, role: 'Customer' }),
    };

    service.login({ email: 'customer@example.com', password: 'secret' }).subscribe();
    const request = http.expectOne(`${API_BASE_URL}/Auth/login`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ email: 'customer@example.com', password: 'secret' });
    request.flush(response);

    expect(localStorage.getItem('token')).toBe(response.token);
    expect(service.isAuthenticated()).toBe(true);
    expect(service.hasRole('Customer')).toBe(true);
  });

  it('does not trust an expired token and clears it', () => {
    localStorage.setItem('token', createToken({ exp: Math.floor(Date.now() / 1000) - 1, role: 'Admin' }));

    expect(service.isAuthenticated()).toBe(false);
    expect(localStorage.getItem('token')).toBeNull();
  });

  it('rejects a token without the requested role', () => {
    localStorage.setItem('token', createToken({ exp: Math.floor(Date.now() / 1000) + 600, role: 'Customer' }));

    expect(service.hasRole('Admin')).toBe(false);
  });
});
