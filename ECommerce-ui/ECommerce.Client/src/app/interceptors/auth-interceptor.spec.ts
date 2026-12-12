import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { API_BASE_URL } from '../services/auth';
import { authInterceptor } from './auth-interceptor';

function createToken(): string {
  const claims = {
    exp: Math.floor(Date.now() / 1000) + 600,
    role: 'Customer',
  };
  return `header.${btoa(JSON.stringify(claims))}.signature`;
}

describe('authInterceptor', () => {
  let client: HttpClient;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    client = TestBed.inject(HttpClient);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('adds a bearer token only to requests for the configured API', () => {
    localStorage.setItem('token', createToken());
    client.get(`${API_BASE_URL}/Products`).subscribe();
    const request = http.expectOne(`${API_BASE_URL}/Products`);
    expect(request.request.headers.get('Authorization')).toBe(`Bearer ${localStorage.getItem('token')}`);
    request.flush([]);

    client.get('https://example.com/api/public').subscribe();
    const externalRequest = http.expectOne('https://example.com/api/public');
    expect(externalRequest.request.headers.has('Authorization')).toBe(false);
    externalRequest.flush({});
  });

  it('clears the session after an unauthorized API response', () => {
    localStorage.setItem('token', createToken());
    client.get(`${API_BASE_URL}/Products`).subscribe({ error: () => undefined });
    http.expectOne(`${API_BASE_URL}/Products`).flush({}, {
      status: 401,
      statusText: 'Unauthorized',
    });

    expect(localStorage.getItem('token')).toBeNull();
  });
});
