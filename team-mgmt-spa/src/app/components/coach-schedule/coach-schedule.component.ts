import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { TeamService } from '../../services/team.service';
import { Team } from '../../../models/team.models';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-coach-schedule',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './coach-schedule.component.html',
  styleUrl: './coach-schedule.component.css'
})
export class CoachScheduleComponent implements OnInit {
  teams: Team[] = [];
  error = '';

  constructor(private teamsSvc: TeamService) {}

  ngOnInit() {
  this.teamsSvc.myTeams().subscribe({
    next: (t: Team[]) => this.teams = t,
    error: () => this.error = 'Failed to load teams'
  });
}


  setMode(team: Team, mode: string, scheduledAt: string | null) {
    this.teamsSvc.setMode(team.id, mode as any, scheduledAt || null).subscribe({
      next: () => Object.assign(team, { mode, scheduledAt }),
      error: e => this.error = e?.error || 'Save failed'
    });
  }
}
