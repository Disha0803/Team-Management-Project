import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PlayersService } from '../../services/players.service';
import { Player } from '../../../models/player.models';
import { RouterModule, Router } from '@angular/router';

@Component({
  selector: 'app-player-requests',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './player-requests.component.html'
})
export class PlayerRequestsComponent implements OnInit {
  player?: Player;
  error = '';

  constructor(private players: PlayersService, private router: Router) {}

  isNewUser = false;

ngOnInit() {
  const id = localStorage.getItem('player_id');
  if (!id) {
    this.isNewUser = true; // show registration form
  } else {
    this.players.get(+id).subscribe({
      next: p => this.player = p,
      error: _ => this.error = 'Failed to load player'
    });
  }
}

}
