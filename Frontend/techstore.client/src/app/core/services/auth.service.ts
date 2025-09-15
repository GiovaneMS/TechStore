import { Inject, Injectable, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, BehaviorSubject, tap } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface LoginRequest {
  email: string;
  senha: string;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
}

export interface TokenRequest {
  accessToken: string;
  refreshToken: string;
}

export interface RegisterRequest {
  nome: string;
  email: string;
  cpf: string;
  dataNascimento: Date;
  senha: string;
}


@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${environment.apiUrl}/auth`;
  private isAuthenticatedSubject = new BehaviorSubject<boolean>(this.hasToken());

  public isAuthenticated$ = this.isAuthenticatedSubject.asObservable();

  constructor(
    private http: HttpClient,
    private router: Router,
    @Inject(PLATFORM_ID) private platformId: Object 
  ) { }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, credentials).pipe(
      tap(response => {
        this.setCookie('accessToken', response.token, 1);
        this.setCookie('refreshToken', response.refreshToken, 7);
        this.isAuthenticatedSubject.next(true);
      })
    );
  }

  refreshToken(): Observable<LoginResponse> {
    const accessToken = this.getCookie('accessToken');
    const refreshToken = this.getCookie('refreshToken');

    if (!accessToken || !refreshToken) {
      this.logout();
      throw new Error('Access token or refresh token not found');
    }

    const tokenRequest: TokenRequest = { accessToken, refreshToken };

    return this.http.post<LoginResponse>(`${this.apiUrl}/refresh`, tokenRequest).pipe(
      tap(response => {
        this.setCookie('accessToken', response.token, 1);
        if (response.refreshToken) {
          this.setCookie('refreshToken', response.refreshToken, 7);
        }
      })
    );
  }

  register(userInfo: RegisterRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/registrar`, userInfo);
  }

  logout(): void {
    this.deleteCookie('accessToken');
    this.deleteCookie('refreshToken');
    this.isAuthenticatedSubject.next(false);
    if (isPlatformBrowser(this.platformId)) {
        this.router.navigate(['/login']);
    }
  }

  getAccessToken(): string | null {
    return this.getCookie('accessToken');
  }

  private hasToken(): boolean {
    return !!this.getCookie('accessToken');
  }


  private setCookie(name: string, value: string, days: number): void {
    if (isPlatformBrowser(this.platformId)) {
      let expires = '';
      if (days) {
        const date = new Date();
        date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
        expires = '; expires=' + date.toUTCString();
      }
      document.cookie = name + '=' + (value || '') + expires + '; path=/';
    }
  }

  private getCookie(name: string): string | null {
    if (isPlatformBrowser(this.platformId)) {
      const nameEQ = name + '=';
      const ca = document.cookie.split(';');
      for (let i = 0; i < ca.length; i++) {
        let c = ca[i];
        while (c.charAt(0) === ' ') c = c.substring(1, c.length);
        if (c.indexOf(nameEQ) === 0) return c.substring(nameEQ.length, c.length);
      }
    }
    return null;
  }

  private deleteCookie(name: string): void {
    if (isPlatformBrowser(this.platformId)) {
      document.cookie = name + '=; Max-Age=-99999999; path=/';
    }
  }
}