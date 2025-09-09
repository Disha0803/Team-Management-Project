import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Team } from '../../models/team.models';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class TeamService {
  private base = 'https://localhost:7251/api/Teams';
  constructor(private http: HttpClient) {}
  all() { return this.http.get<Team[]>(this.base); }                 // admin
  myTeams() { return this.http.get<Team[]>(`${this.base}/my`); }     // coach
  setMode(teamId:number, mode:'Rest'|'Practice'|'Match', when?:string|null) {
    return this.http.put(`${this.base}/${teamId}/mode`, { mode, scheduledAt: when ?? null });
  }
  list(): Observable<Team[]> {
    return this.http.get<Team[]>(this.base);
  }
}
