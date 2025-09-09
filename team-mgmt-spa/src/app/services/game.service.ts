import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Game } from '../../models/game.models';

@Injectable({ providedIn: 'root' })
export class GamesService {
  [x: string]: any;
  private base = 'https://localhost:7251/api/Games';

  constructor(private http: HttpClient) {}

  getGames(): Observable<Game[]> {
    return this.http.get<Game[]>(this.base);
  }

  create(payload: Partial<Game>) {
    return this.http.post<Game>(this.base, payload);
  }

update(id: number, payload: Partial<Game>) {
  return this.http.put<Game>(`${this.base}/${id}`, payload);
}

remove(id: number) {
  return this.http.delete(`${this.base}/${id}`);
}


  getCoaches() {
  return this.http.get<{ coachId: string; name: string; }[]>(`${this.base}/coaches`);
}

 
}
