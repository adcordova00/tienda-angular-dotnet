import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, catchError, map, of, tap } from 'rxjs';
import { API_URL } from './api.config';

export interface SessionResponse {
  username: string;
  expiresAt: string;
}

const USERNAME_KEY = 'username';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);

  private readonly _username = signal<string | null>(localStorage.getItem(USERNAME_KEY));
  readonly username = this._username.asReadonly();
  readonly isLoggedIn = computed(() => this._username() !== null);

  login(username: string, password: string): Observable<SessionResponse> {
    return this.http
      .post<SessionResponse>(`${API_URL}/auth/login`, { username, password })
      .pipe(tap((session) => this.setUser(session.username)));
  }

  /** Pregunta al backend si la sesión (cookie HttpOnly) sigue activa. */
  validateSession(): Observable<boolean> {
    return this.http.get<SessionResponse>(`${API_URL}/auth/validate`).pipe(
      tap((session) => this.setUser(session.username)),
      map(() => true),
      catchError(() => {
        this.clearUser();
        return of(false);
      }),
    );
  }

  logout(): Observable<void> {
    return this.http.post<void>(`${API_URL}/auth/logout`, {}).pipe(
      catchError(() => of(undefined)),
      tap(() => this.clearUser()),
    );
  }

  clearUser(): void {
    localStorage.removeItem(USERNAME_KEY);
    this._username.set(null);
  }

  private setUser(username: string): void {
    localStorage.setItem(USERNAME_KEY, username);
    this._username.set(username);
  }
}
