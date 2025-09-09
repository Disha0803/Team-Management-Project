import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, tap } from 'rxjs';
import { AuthResponse, LoginRequest, RegisterRequest, UserProfile } from '../../models/auth.models';
import { TokenService } from './token.service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private base = 'https://localhost:7251/api'; // hardcoded base URL

  private _isAuth = new BehaviorSubject<boolean>(false);
  isAuthenticated$ = this._isAuth.asObservable();

  constructor(private http: HttpClient, private tokens: TokenService) {
    this._isAuth.next(!this.tokens.isExpired(this.tokens.getAccessToken()));
  }

  login(payload: LoginRequest) {
    return this.http.post<AuthResponse>(`${this.base}/Account/login`, payload)
      .pipe(tap(res => {
        this.tokens.setTokens(res.token, res.refreshToken);
        this._isAuth.next(true);
      }));
  }

  register(payload: RegisterRequest) {
    return this.http.post(`${this.base}/Account/register`, payload);
  }

  logout() {
    this.tokens.clear();
    this._isAuth.next(false);
  }

  profile() {
    return this.http.get<UserProfile>(`${this.base}/Account/profile`);
  }

  hasRole(role: string | string[]) {
    const roles = this.tokens.getRoles();
    const needed = Array.isArray(role) ? role : [role];
    return needed.some(r => roles.includes(r));
  }
}
