// src/app/services/health.service.ts
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface HealthCheckRequest {
  playerId?: number;
  name: string;
  age: number;
  heightCm: number;
  weightKg: number;
  attendanceLast30Days: number;
  fatigueLevel: number;
  dietQuality: string;
  reportsDizziness?: boolean;
  reportsPaleness?: boolean;
  notes?: string;
}

export interface HealthCheckResult {
  playerId: number;
  name: string;
  bmi: number;
  bmiCategory: string;
  riskScore: number;
  status: string;
  foodRecommendations: string[];
  mealTips: string[];
  recommendedGameType: string;
  actionableRecommendations: string[];
  predictedLabel?: number; // optional (from ML)
  scores?: number[];       // optional (from ML)
}

@Injectable({ providedIn: 'root' })
export class HealthService {
  private base = 'https://localhost:7251/api/ai/health';

  constructor(private http: HttpClient) {}

  // If your app uses an HttpInterceptor to attach JWT, prefer that.
  // If you need to attach token manually, pass token string to this method.
  checkHealth(payload: HealthCheckRequest, token?: string): Observable<HealthCheckResult> {
    const url = `${this.base}/check`;
    if (token) {
      const headers = new HttpHeaders({ Authorization: `Bearer ${token}` });
      return this.http.post<HealthCheckResult>(url, payload, { headers });
    }
    return this.http.post<HealthCheckResult>(url, payload);
  }

  // optional: team summary
  getTeamSummary() {
    return this.http.get<any>(`${this.base}/summary`);
  }
}
