import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { PlayerJoinRequest } from '../../models/join-request.models';
import { Player } from '../../models/player.models';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PlayersService {
private base = 'https://localhost:7251/api/Players';
  constructor(private http: HttpClient) {}
  register(body:{name:string;age:number;category:string;biddingPrice:number;gameId:number}) {
    return this.http.post<{playerId:number;requestId:number}>(`${this.base}/register`, body);
  }
  pendingRequests() 
  { return this.http.get<PlayerJoinRequest[]>(`${this.base}/pending-requests`); } // admin
  approve(requestId:number, teamId:number) 
  { return this.http.put(`${this.base}/requests/${requestId}/approve`, { teamId }); }
  reject(requestId:number) 
  { return this.http.put(`${this.base}/requests/${requestId}/reject`, {}); }
  get(id:number) 
  { return this.http.get<Player>(`${this.base}/${id}`); 
}
getAll(): Observable<Player[]> {
    return this.http.get<Player[]>(this.base);
  }

  getByTeam(teamId: number): Observable<Player[]> {
    return this.http.get<Player[]>(`${this.base}/team/${teamId}`);
  }

  getByGame(gameId: number): Observable<Player[]> {
    return this.http.get<Player[]>(`${this.base}/game/${gameId}`);
  }
  update(playerId: number, player: Player): Observable<Player> {
    return this.http.put<Player>(`${this.base}/${playerId}`, player);
  }

  // Delete a player
  delete(playerId: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${playerId}`);
  }
}
