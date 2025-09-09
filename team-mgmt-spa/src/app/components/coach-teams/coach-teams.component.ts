import { Component, OnInit } from '@angular/core';
import { Team } from '../../../models/team.models';
import { TeamService } from '../../services/team.service';
import { CommonModule, DatePipe } from '@angular/common';

@Component({
  selector: 'app-coach-teams',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './coach-teams.component.html',
  styleUrl: './coach-teams.component.css'
})
export class CoachTeamsComponent implements OnInit {
  teams: Team[] = [];
  constructor(private api: TeamService) {}
  ngOnInit(){ this.api.myTeams().subscribe(t => this.teams = t); }
  setMode(t: Team, mode: any, when: string | null){
    this.api.setMode(t.id, mode, when).subscribe(()=> Object.assign(t,{mode,scheduledAt:when}));
  }
}
