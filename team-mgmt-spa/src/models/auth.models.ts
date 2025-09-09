export interface LoginRequest { username: string; password: string; }
export interface RegisterRequest { username: string; password: string; email?: string; }
export interface AuthResponse { token: string; refreshToken?: string; }
export interface UserProfile { id?: string | number; username: string; roles: string[]; email?: string; }
