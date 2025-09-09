import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { GamesService } from '../../services/game.service';
import { Game } from '../../../models/game.models';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-games-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './games-list.component.html',
  styleUrls: ['./games-list.component.css']
})
export class GamesListComponent implements OnInit {
  games: Game[] = [];
  loading = false;
  error: string | null = null;

  // simple fallback thumbnails (put matching files in /assets/images or change paths)
  private fallbacks = [
    '/assets/images/sport-1.jpg',
    '/assets/images/sport-2.jpg',
    '/assets/images/sport-3.jpg',
    '/assets/images/sport-4.jpg'
  ];

  constructor(private gamesService: GamesService, private router: Router) {}

  ngOnInit(): void {
    this.loadGames();
  }

  loadGames(): void {
    this.loading = true;
    this.error = null;
    this.gamesService.getGames().subscribe({
      next: (res: Game[]) => {
        this.games = Array.isArray(res) ? res : [];
        this.loading = false;
      },
      error: (err) => {
        console.error('Games API error', err);
        this.error = 'Unable to load programs right now.';
        this.loading = false;
      }
    });
  }

  // choose a thumbnail (use your real field if present)
  thumbFor(game: Game, idx: number): string {
    // if your Game includes an image field, return that instead
    return this.fallbacks[idx % this.fallbacks.length];
  }

  // when clicking a card - navigate to detail (optional)
  openGame(game: Game) {
    // If you don't want navigation, replace with whatever action you want.
    this.router.navigate(['/programs', game.gameId]);
  }

  onImgError(ev: Event) {
    (ev.target as HTMLImageElement).src = '/assets/images/image-fallback.png';
  }
}
