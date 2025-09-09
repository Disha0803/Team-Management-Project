import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { TokenService } from '../../services/token.service';
import { Player } from '../../../models/player.models';
import { Team } from '../../../models/team.models';
import { Game } from '../../../models/game.models';
import { RouterModule } from '@angular/router';
import { Subject, of } from 'rxjs';
import { catchError, switchMap, takeUntil, map } from 'rxjs/operators';
import { GamesService } from '../../services/game.service';

@Component({
  selector: 'app-player-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './player-dashboard.component.html',
  styleUrls: ['./player-dashboard.component.css']
})
export class PlayerDashboardComponent implements OnInit, OnDestroy {
  player?: Player | null = null;
  team?: Team | null = null;
  game?: Game | null = null;
  loading = false;
  error?: string | undefined;
  

  private baseUrl = 'https://localhost:7251/api';
  private destroy$ = new Subject<void>();

  constructor(private http: HttpClient, public tokens: TokenService) {}

  ngOnInit(): void {
    this.loadDashboard();
    
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadDashboard() {
    this.error = undefined;
    this.loading = true;

    const tokenUserId = this.tokens.getUserId();
    const storagePlayerId = localStorage.getItem('player_id');
    const playerId = tokenUserId ?? storagePlayerId;

    console.log('tokenUserId=', tokenUserId, 'storagePlayerId=', storagePlayerId, 'using playerId=', playerId);

    if (!playerId) {
      this.error = 'Not logged in';
      this.loading = false;
      return;
    }

    // Load player and then (optionally) team and game
    this.http.get<any>(`${this.baseUrl}/Players/${playerId}`)
      .pipe(
        takeUntil(this.destroy$),
        map(raw => {
          console.log('Raw player from API:', raw);

          const p: Player = {
            // defensive mapping: adapt to your API shape
            playerId: Number(raw.playerId ?? raw.id ?? 0),
            id: raw.id ?? raw.playerId ?? null,
            name: raw.name ?? raw.userName ?? raw.username ?? raw.displayName ?? '',
            age: Number(raw.age ?? 0),
            category: String(raw.category ?? ''),
            biddingPrice: Number(raw.biddingPrice ?? 0),
            teamId: raw.teamId ?? raw.team?.id ?? raw.team_id ?? null,
            gameId: raw.gameId ?? raw.game?.id ?? raw.game_id ?? null,
            status: String(raw.status ?? raw.state ?? '')
          };

          return p;
        }),
        // switch to fetching team (if present)
        switchMap((player: Player) => {
          this.player = player;
          const rawTeamId = player.teamId;
          const teamIdNum = rawTeamId == null ? null : Number(rawTeamId);
          console.log('Resolved teamIdNum =', teamIdNum);

          if (!teamIdNum || Number.isNaN(teamIdNum) || teamIdNum <= 0) {
            // no team: return an observable with null team & game so downstream still runs
            return of({ team: null as Team | null, game: null as Game | null });
          }

          const teamUrl = `${this.baseUrl}/Teams/${teamIdNum}`;
          return this.http.get<Team>(teamUrl).pipe(
            takeUntil(this.destroy$),
            switchMap(team => {
              this.team = team;
              // attempt to resolve gameId from team, else fallback to player.gameId
              const gId = (team as any).gameId ?? (team as any).game?.id ?? player.gameId ?? null;
              if (gId && !Number.isNaN(Number(gId))) {
                const gameUrl = `${this.baseUrl}/Games/${gId}`;
                return this.http.get<Game>(gameUrl).pipe(
                  map(g => ({ team, game: g })),
                  catchError(err => {
                    // game failed, but we don't fail the whole chain
                    console.error('Game load failed', err);
                    return of({ team, game: null as Game | null });
                  })
                );
              } else {
                return of({ team, game: null as Game | null });
              }
            }),
            catchError(err => {
              // team failed -> log and return nulls so subscribe block handles user message
              console.error('Team load failed', err);
              return of({ team: null as Team | null, game: null as Game | null, _teamError: err });
            })
          );
        }),
        catchError(err => {
          // player failed - set error and return a null result so subscribe continues
          console.error('Player load failed', err);
          this.error = 'Failed to load player';
          return of({ team: null as Team | null, game: null as Game | null });
        })
      )
      .subscribe(result => {
        // Result may be { team, game } or may contain _teamError
        if ((result as any)._teamError) {
          const e = (result as any)._teamError;
          if (e?.status === 404) {
            this.error = 'Team not found';
          } else {
            // keep any existing error or set a new one
            this.error = this.error ?? 'Failed to load team';
          }
        }

        // assign team/game if present (some assignments are already done in the chain)
        this.team = (result as any).team ?? this.team ?? null;
        this.game = (result as any).game ?? this.game ?? null;

        this.loading = false;
        console.log('Final player=', this.player, 'team=', this.team, 'game=', this.game, 'error=', this.error);
      });
  }
}
