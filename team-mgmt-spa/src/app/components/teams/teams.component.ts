import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TeamService } from '../../services/team.service';
import { Team } from '../../../models/team.models';

@Component({
  selector: 'app-teams',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './teams.component.html'
})
export class TeamsComponent implements OnInit {
  teams: Team[] = [];
  loading = false;
  error = '';
  constructor(private api: TeamService) {}
  ngOnInit() {
    this.loading = true;
    this.api.list().subscribe({
      next: data => { this.teams = data; this.loading = false; },
      error: _ => { this.error = 'Failed to load teams'; this.loading = false; }
    });
  }
}
