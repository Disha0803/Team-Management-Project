// token.service.ts
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class TokenService {
  private readonly ACCESS_KEY = 'access_token';
  private readonly REFRESH_KEY = 'refresh_token';

  /** Save tokens (access required, refresh optional) */
  setTokens(access: string, refresh?: string): void {
    localStorage.setItem(this.ACCESS_KEY, access);
    if (refresh) localStorage.setItem(this.REFRESH_KEY, refresh);
  }

  getAccessToken(): string | null {
    return localStorage.getItem(this.ACCESS_KEY);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(this.REFRESH_KEY);
  }

  clear(): void {
    localStorage.removeItem(this.ACCESS_KEY);
    localStorage.removeItem(this.REFRESH_KEY);
  }

  isLoggedIn(): boolean {
    return !!this.getAccessToken() && !this.isExpired();
  }

  /**
   * Returns true if the provided token (or current access token when omitted) is expired.
   * Safe: returns true if token missing or can't be decoded.
   */
  isExpired(token?: string | null): boolean {
    const t = token ?? this.getAccessToken();
    if (!t) return true;
    const exp = this.getExpiry(t);
    if (!exp) return true;
    return exp < Math.floor(Date.now() / 1000);
  }

  /**
   * Returns numeric expiry (seconds since epoch) or null if not present/decodable.
   */
  getExpiry(token?: string | null): number | null {
    const payload = this.getDecodedPayload(token);
    if (!payload) return null;
    const exp = payload.exp ?? payload['expires'] ?? null;
    return typeof exp === 'number' ? exp : (exp ? Number(exp) : null);
  }

  /**
   * Decode the JWT payload safely without external dependency.
   * Returns the decoded payload object or null on error.
   */
  getDecodedPayload<T = any>(token?: string | null): T | null {
    const t = token ?? this.getAccessToken();
    if (!t) return null;
    try {
      const parts = t.split('.');
      if (parts.length < 2) return null;
      const payload = parts[1];
      const json = this.base64UrlDecode(payload);
      return JSON.parse(json) as T;
    } catch (e) {
      console.warn('Token decode failed', e);
      return null;
    }
  }

  /**
   * Get a claim value by key. Returns defaultValue if not found.
   */
  getClaim<T = any>(key: string, defaultValue: T | null = null): T | null {
    const payload = this.getDecodedPayload() as any;
    if (!payload) return defaultValue;
    // Support nested claims using dot notation
    const parts = key.split('.');
    let cur: any = payload;
    for (const p of parts) {
      if (cur && Object.prototype.hasOwnProperty.call(cur, p)) {
        cur = cur[p];
      } else {
        return defaultValue;
      }
    }
    return (cur as T) ?? defaultValue;
  }

  /**
   * Friendly helper: get user/player id from common claim names.
   */
  getUserId(): string | null {
    const payload = this.getDecodedPayload() as any;
    if (!payload) return null;
    return (
      payload['playerId'] ??
      payload['userId'] ??
      payload['id'] ??
      payload['sub'] ??
      null
    );
  }

  /**
   * Return roles as string[] (handles array or single role string).
   * Looks in common claim keys but you can pass a custom key.
   */
  getRoles(claimKey = 'roles'): string[] {
    const payload = this.getDecodedPayload() as any;
    if (!payload) return [];

    const candidates = [
      payload[claimKey],
      payload['role'],
      payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
    ];

    for (const c of candidates) {
      if (!c && c !== 0) continue;
      if (Array.isArray(c)) return c.filter(Boolean).map(String);
      if (typeof c === 'string') {
        try {
          // if it's a JSON array in string form e.g. '["Admin"]'
          const maybe = JSON.parse(c);
          if (Array.isArray(maybe)) return maybe.filter(Boolean).map(String);
        } catch { /* ignore */ }
        return c ? [c] : [];
      }
      // other types -> coerce
      return [String(c)];
    }
    return [];
  }

  /**
   * Base64-url decode helper that preserves UTF-8 characters.
   */
  private base64UrlDecode(input: string): string {
    // Replace URL-safe chars
    input = input.replace(/-/g, '+').replace(/_/g, '/');
    // Pad with '='
    const pad = input.length % 4;
    if (pad) {
      input += '='.repeat(4 - pad);
    }
    // atob -> handle binary -> decode UTF-8
    try {
      const binary = atob(input);
      // Convert binary string to percent-encoded, then decodeURIComponent to get UTF-8 string
      const escaped = binary.split('').map(c => {
        const code = c.charCodeAt(0).toString(16).padStart(2, '0');
        return '%' + code;
      }).join('');
      return decodeURIComponent(escaped);
    } catch (e) {
      // Fallback: return raw atob result (may be fine for ASCII-only payloads)
      try { return atob(input); } catch { throw e; }
    }
  }

  /**
   * Optional: attempt refresh if access token expired.
   * NOTE: implement actual refresh call to your API and return a Promise/Observable.
   * This is only a placeholder to show where to plug refresh logic.
   */
  async refreshIfNeeded(refreshFn?: (refreshToken: string | null) => Promise<{ access: string, refresh?: string } | null>): Promise<boolean> {
    if (!this.isExpired()) return true;
    if (!refreshFn) {
      console.warn('No refresh function provided.');
      return false;
    }
    const refreshToken = this.getRefreshToken();
    if (!refreshToken) return false;
    try {
      const res = await refreshFn(refreshToken);
      if (!res || !res.access) return false;
      this.setTokens(res.access, res.refresh);
      return true;
    } catch (err) {
      console.error('Refresh failed', err);
      this.clear();
      return false;
    }
  }
  /** Backwards-compatible alias used in older code */
getPlayerId(): string | null {
  return this.getUserId();
}

}
