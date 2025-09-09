import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GamesService } from '../../services/game.service';
import { TeamService } from '../../services/team.service';
import { Game } from '../../../models/game.models';
import { Team } from '../../../models/team.models';
import { Router } from '@angular/router';

@Component({
  selector: 'app-player-teams',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './player-teams.component.html'
})
export class PlayerTeamsComponent implements OnInit {
  games: Game[] = [];
  teams: Team[] = [];
  grouped: Record<number, Team[]> = {};
  error = '';

  constructor(private gs: GamesService, private ts: TeamService, private router: Router) {}

  ngOnInit() {
    Promise.all([this.gs['getGames']().toPromise(), this.ts.list().toPromise()])
      .then(([games, teams]) => {
  this.games = games!;
  this.teams = teams!;
  (teams ?? []).forEach((t: Team) => (this.grouped[t.gameId] ??= []).push(t));
})

      .catch(_ => this.error = 'Failed to load games/teams');
  }

  requestJoin(gameId: number) {
    // Send to signup page with chosen game preselected
    this.router.navigate(['/register'], { queryParams: { gameId } });
  }
}
