import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { PlayersService } from '../../services/players.service';
import { Game } from '../../../models/game.models';
import { GamesService } from '../../services/game.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'sign-up',
  imports: [CommonModule, ReactiveFormsModule],
  standalone: true,
  templateUrl: './signup.component.html',
  styleUrls: ['./signup.component.css']
})
export class SignupComponent implements OnInit {
  form = new FormGroup({
    name: new FormControl('', { validators: [Validators.required], nonNullable: true }),
    age: new FormControl(12, { validators: [Validators.required, Validators.min(5)], nonNullable: true }),
    category: new FormControl('', { validators: [Validators.required], nonNullable: true }),
    biddingPrice: new FormControl(0, { validators: [Validators.required, Validators.min(0)], nonNullable: true }),
    gameId: new FormControl<number | null>(null, { validators: [Validators.required] })
  });

  games: Game[] = [];
  loading = false;
  error = '';
  success = '';

  constructor(private playersService: PlayersService, private gamesSvc: GamesService) {}

  ngOnInit() {
    this.gamesSvc.getGames().subscribe({
      next: g => this.games = g,
      error: err => {
        console.error('Failed to load games', err);
        this.error = 'Failed to load games';
      }
    });
  }

  submit() {
    this.error = '';
    this.success = '';

    if (this.form.invalid) {
      this.error = 'Please fill all required fields';
      return;
    }

    this.loading = true;

    const dto = {
      name: this.form.value.name!,
      age: Number(this.form.value.age),
      category: this.form.value.category!,
      biddingPrice: Number(this.form.value.biddingPrice),
      gameId: Number(this.form.value.gameId)
    };

    // Use PlayersService.register (creates Player + JoinRequest on backend)
    this.playersService.register(dto).subscribe({
      next: (res) => {
        this.loading = false;
        this.success = 'Your join request has been sent successfully!';
        // store ids if you want to show later
        if (res?.playerId) localStorage.setItem('player_id', String(res.playerId));
        if (res?.requestId) localStorage.setItem('request_id', String(res.requestId));
        this.form.reset({ age: 12, biddingPrice: 0, gameId: null });
      },
      error: (e) => {
        console.error('Register failed', e);
        this.loading = false;
        // surface helpful message if backend returned one
        this.error = e?.error?.message || 'Failed to send join request';
      }
    });
  }
}
