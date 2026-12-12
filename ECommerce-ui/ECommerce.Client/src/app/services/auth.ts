
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { jwtDecode } from 'jwt-decode';
import { Observable, tap } from 'rxjs';

export const API_BASE_URL = 'https://localhost:7260/api';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

export interface AuthResponse {
  userId: number;
  name: string;
  email: string;
  role: string;
  token: string;
}

interface JwtClaims {
  exp?: number;
  role?: string | string[];
  roles?: string | string[];
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'?: string | string[];
}

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private readonly apiUrl = `${API_BASE_URL}/Auth`;

  constructor(private http: HttpClient) {}

  login(data: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, data).pipe(
      tap(response => this.storeToken(response.token)),
    );
  }

  register(data: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, data);
  }

  getAccessToken(): string | null {
    const token = localStorage.getItem('token');
    if (!token) {
      return null;
    }

    try {
      const claims = jwtDecode<JwtClaims>(token);
      if (!claims.exp || claims.exp * 1000 <= Date.now()) {
        this.logout();
        return null;
      }
      return token;
    } catch {
      this.logout();
      return null;
    }
  }

  isAuthenticated(): boolean {
    return this.getAccessToken() !== null;
  }

  hasRole(role: string): boolean {
    const token = this.getAccessToken();
    if (!token) {
      return false;
    }

    const claims = jwtDecode<JwtClaims>(token);
    const roleClaim = claims.role ?? claims.roles ??
      claims['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
    const roles = Array.isArray(roleClaim) ? roleClaim : roleClaim ? [roleClaim] : [];
    return roles.some(value => value.toLowerCase() === role.toLowerCase());
  }

  logout(): void {
    localStorage.removeItem('token');
  }

  private storeToken(token: string): void {
    localStorage.setItem('token', token);
  }
}
