import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { LoginResponse } from '../models/api';

const ACCESS = 'restaurants.accessToken';
const REFRESH = 'restaurants.refreshToken';
const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = `${environment.apiBaseUrl}/api/identity`;
  readonly email = signal<string | null>(null);
  readonly roles = signal<string[]>([]);

  constructor(private http: HttpClient, private router: Router) {
    this.hydrateFromToken();
  }

  isLoggedIn(): boolean {
    return !!this.getAccessToken();
  }

  hasRole(role: string): boolean {
    return this.roles().includes(role);
  }

  hasAnyRole(...roles: string[]): boolean {
    return roles.some((role) => this.hasRole(role));
  }

  getAccessToken(): string | null {
    return localStorage.getItem(ACCESS);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(REFRESH);
  }

  register(email: string, password: string) {
    return this.http.post(`${this.api}/register`, { email, password });
  }

  login(email: string, password: string) {
    return this.http
      .post<LoginResponse>(`${this.api}/login?useCookies=false`, { email, password })
      .pipe(tap((res) => this.storeTokens(res)));
  }

  refresh() {
    const refreshToken = this.getRefreshToken();
    return this.http.post<LoginResponse>(`${this.api}/refresh`, { refreshToken }).pipe(
      tap((res) => this.storeTokens(res))
    );
  }

  logout(redirect = true): void {
    localStorage.removeItem(ACCESS);
    localStorage.removeItem(REFRESH);
    this.email.set(null);
    this.roles.set([]);
    if (redirect) {
      void this.router.navigate(['/login']);
    }
  }

  private storeTokens(res: LoginResponse): void {
    localStorage.setItem(ACCESS, res.accessToken);
    localStorage.setItem(REFRESH, res.refreshToken);
    this.hydrateFromToken();
  }

  private hydrateFromToken(): void {
    const token = this.getAccessToken();
    if (!token) {
      this.email.set(null);
      this.roles.set([]);
      return;
    }
    const payload = decodeJwt(token);
    const email = (payload['email'] ??
      payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] ??
      payload['unique_name'] ??
      payload['sub']) as string | undefined;
    this.email.set(email ?? null);
    const raw = payload[ROLE_CLAIM] ?? payload['role'];
    const roles = Array.isArray(raw) ? raw : raw ? [raw] : [];
    this.roles.set(roles.map(String));
  }
}

function decodeJwt(token: string): Record<string, unknown> {
  try {
    const part = token.split('.')[1];
    const json = atob(part.replace(/-/g, '+').replace(/_/g, '/'));
    return JSON.parse(json) as Record<string, unknown>;
  } catch {
    return {};
  }
}
