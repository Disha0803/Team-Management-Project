import { AfterViewInit, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PlayersService } from '../../services/players.service';
import { TeamService } from '../../services/team.service';
import { PlayerJoinRequest } from '../../../models/join-request.models';
import { Team } from '../../../models/team.models';
import { Game } from '../../../models/game.models';

declare const bootstrap: any;

@Component({
  selector: 'app-admin-requests',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-requests.component.html',
  styleUrl: './admin-requests.component.css'
})
export class AdminRequestsComponent implements OnInit, AfterViewInit {
  requests: PlayerJoinRequest[] = [];
  teamsByGame: Record<number, Team[]> = {};
  games: Record<number, Game> = {};
  error = '';

  currentRequest?: PlayerJoinRequest;
  selectedTeamId: number | null = null;
  private approveModal: any;

  constructor(
    private playersService: PlayersService,
    private teamService: TeamService
  ) {}

  ngOnInit() {
    this.loadRequests();
    this.loadTeams();
    this.loadGames();
  }

  ngAfterViewInit(): void {
    const el = document.getElementById('approveRequestModal');
    if (el) this.approveModal = new bootstrap.Modal(el, { backdrop: 'static' });
  }

  loadRequests() {
    this.playersService.pendingRequests().subscribe({
      next: (res) => this.requests = res ?? [],
      error: () => this.error = 'Failed to load requests',
    });
  }

  loadTeams() {
    this.teamService.list().subscribe({
      next: (teams) => {
        this.teamsByGame = {};
        teams.forEach(t => {
          if (!this.teamsByGame[t.gameId]) this.teamsByGame[t.gameId] = [];
          this.teamsByGame[t.gameId].push(t);
        });
      }
    });
  }

  loadGames() {
    fetch('https://localhost:7251/api/Games')
      .then(r => r.json())
      .then((data: Game[]) => {
        this.games = {};
        data.forEach(g => this.games[g.gameId] = g);
      });
  }

  openApproveModal(req: PlayerJoinRequest) {
    this.currentRequest = req;
    this.selectedTeamId = req.teamId ?? null;
    this.error = '';
    this.approveModal?.show();
  }

  closeApproveModal() {
    this.approveModal?.hide();
    this.currentRequest = undefined;
    this.selectedTeamId = null;
  }

  confirmApprove() {
    if (!this.currentRequest || !this.selectedTeamId) return;

    this.playersService.approve(this.currentRequest.requestId, this.selectedTeamId).subscribe({
      next: () => {
        this.requests = this.requests.filter(r => r.requestId !== this.currentRequest?.requestId);
        this.closeApproveModal();
      },
      error: () => this.error = 'Approval failed',
    });
  }

  quickApprove(req: PlayerJoinRequest, teamValue: string | number) {
    const teamId = Number(teamValue);
    if (!teamId) return;

    this.playersService.approve(req.requestId, teamId).subscribe({
      next: () => this.requests = this.requests.filter(r => r.requestId !== req.requestId),
      error: () => alert('Approval failed'),
    });
  }

  doReject(requestId: number) {
  if (!confirm('Are you sure you want to reject this request?')) return;
  this.playersService.reject(requestId).subscribe({
    next: () => {
      this.requests = this.requests.filter(r => r.requestId !== requestId);
    },
    error: (err) => {
      console.error('Reject failed', err);
      alert('Reject failed: ' + (err?.error || err?.message || ''));
    }
  });
}


  teamsForRequest(req?: PlayerJoinRequest): Team[] {
    if (!req || req.gameId == null) return [];
    return this.teamsByGame[req.gameId] ?? [];
  }

  gameName(req?: PlayerJoinRequest): string {
    if (!req || req.gameId == null) return 'N/A';
    return this.games[req.gameId]?.name ?? (`Game#${req.gameId}`);
  }
}
