import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { Game } from '../../../models/game.models';
import { GamesService } from '../../services/game.service';

@Component({
  selector: 'app-admin-games',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './admin-games.component.html',
  styleUrl: './admin-games.component.css'
})
export class AdminGamesComponent implements OnInit {
  games: Game[] = [];
  form!: FormGroup;
  editing?: Game | null = null;
  loading = false;
  error = '';

  constructor(private fb: FormBuilder, private svc: GamesService) {}
  coaches: { coachId: string; name: string }[] = [];
  ngOnInit() {
    this.form = this.fb.group({
      name: ['', Validators.required],
      coachId: ['']
    });
    this.load();
    this.svc.getCoaches().subscribe(c => this.coaches = c);
  }

  load() {
    this.svc.getGames().subscribe({
      next: (g: Game[]) => {
        console.log('✅ Games from API:', g); 
        this.games = g;
      },
      error: _ => this.error = 'Failed to load games'
    });
  }

  edit(g: Game) {
    this.editing = g;
    this.form.patchValue({ name: g.name, coachId: g.coachId ?? '' });
  }

  cancel() {
    this.editing = null;
    this.form.reset();
  }

  save() {
  if (this.form.invalid) return;
  this.loading = true;

  const payload = { 
    name: this.form.value.name, 
    coachId: this.form.value.coachId || null 
  };

  if (this.editing) {
    this.svc.update(this.editing.gameId, payload).subscribe({
      next: () => {
        this.loading = false;
        this.editing = null;
        this.form.reset();
        this.load();
      },
      error: err => {
        this.loading = false;
        this.error = err?.message || 'Update failed';
      }
    });
  } else {
    this.svc.create(payload).subscribe({
      next: () => {
        this.loading = false;
        this.form.reset();
        this.load();
      },
      error: err => {
        this.loading = false;
        this.error = err?.message || 'Create failed';
      }
    });
  }
}


  remove(id: number) {
  if (!confirm('Delete this game?')) return;
  this.svc.remove(id).subscribe({
    next: () => this.load(),
    error: _ => this.error = 'Delete failed'
  });
}


  



  


}
