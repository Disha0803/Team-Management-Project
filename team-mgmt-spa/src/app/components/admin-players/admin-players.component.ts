import { Component, OnInit, AfterViewInit, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PlayersService } from '../../services/players.service';
import { TeamService } from '../../services/team.service';
import { Player } from '../../../models/player.models';
import { Team } from '../../../models/team.models';
import { HttpClient } from '@angular/common/http';
import { Game } from '../../../models/game.models';

declare var bootstrap: any;

@Component({
  selector: 'app-admin-players',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-players.component.html',
  styleUrl:'./admin-players.component.css'
})
export class AdminPlayersComponent implements OnInit, AfterViewInit {
  @ViewChild('editPlayerModal', { static: false }) modalRef!: ElementRef;
  playersList: Player[] = [];
  allPlayers: Player[] = [];
  teams: Team[] = [];
  games: Game[] = [];
  gameMap: Record<number, string> = {};
  error = '';

  selectedTeamId: number | null = null;
  selectedGameId: number | null = null;



  editingPlayer: Player = {} as Player;
  private editModal: any;

  constructor(
    private playersService: PlayersService,
    private teamService: TeamService,
    private http: HttpClient
  ) {}

  ngOnInit(): void {
    this.loadTeams();
    this.loadPlayers();
    this.loadGames();
  }

  ngAfterViewInit(): void {
    if (this.modalRef?.nativeElement) {
      this.editModal = new bootstrap.Modal(this.modalRef.nativeElement);
    } else {
      // fallback: try to find by id (defensive)
      const el = document.getElementById('editPlayerModal');
      if (el) this.editModal = new bootstrap.Modal(el);
    }
  }

  editPlayer(player: Player) {
    // clone to avoid mutating original
    this.editingPlayer = { ...player };

    // set canonical ids
    const id = this.getId(this.editingPlayer);
    if (id) {
      (this.editingPlayer as any).playerId = id;
      (this.editingPlayer as any).id = id;
    }

    // ensure modal instance exists (lazy init)
    if (!this.editModal && this.modalRef?.nativeElement) {
      this.editModal = new bootstrap.Modal(this.modalRef.nativeElement);
    }
   
    if (!this.editModal) {
      console.warn('Modal instance missing — cannot show edit modal');
      return;
    }

    this.editModal.show();
  }


  loadTeams(): void {
    this.teamService.list().subscribe({
      next: res => this.teams = res,
      error: err => console.error('Error loading teams:', err)
    });
  }

  loadPlayers(): void {
    this.playersService.getAll().subscribe({
      next: res => {
        this.playersList = res;
        this.allPlayers = res;
      },
      error: err => {
        console.error('Error loading players:', err);
        this.error = 'Failed to load players';
      }
    });
  }

  loadGames(): void {
    this.http.get<Game[]>('https://localhost:7251/api/Games').subscribe({
      next: res => {
        this.games = res;
        this.gameMap = {};
        res.forEach(g => this.gameMap[g.gameId] = g.name);
      },
      error: err => console.error('Error loading games:', err)
    });
  }


  private getId(playerOrId: any): number {
    if (typeof playerOrId === 'number') return playerOrId;
    const raw = playerOrId?.playerId ?? playerOrId?.id ?? 0;
    return Number(raw);
  }

  trackById(index: number, item: Player) {
    return this.getId(item) || index;
  }

  getDisplayId(p: Player) {
    return this.getId(p);
  }

  applyFilters(): void {
  const teamId = this.selectedTeamId != null ? Number(this.selectedTeamId) : null;
  const gameId = this.selectedGameId != null ? Number(this.selectedGameId) : null;

  this.playersList = this.allPlayers.filter(p => {
    let match = true;
    if (teamId != null) match = match && p.teamId === teamId;
    if (gameId != null) match = match && p.gameId === gameId;
    return match;
  });
}


  getTeamName(teamId: number | null | undefined): string {
    return this.teams.find(t => t.id === teamId)?.name || 'Unassigned';
  }

  getGameName(gameId: number | null | undefined): string {
    if (!gameId) return 'N/A';
    return this.gameMap[gameId] || 'N/A';
  }

  // 
//   editPlayer(player: Player) {
//   // clone to avoid mutating original object
//   this.editingPlayer = { ...player };

//   // ensure editingPlayer has both possible id fields (optional)
//   const id = this.getId(this.editingPlayer);
//   if (id && !(this.editingPlayer as any).playerId) (this.editingPlayer as any).playerId = id;
//   if (id && !(this.editingPlayer as any).id) (this.editingPlayer as any).id = id;

//   // Defensive: ensure modal instance exists
//   if (!this.editModal) {
//     // try to init lazily if ngAfterViewInit didn't run or modal element was not present
//     try {
//       this.editModal = new (bootstrap.Modal)(document.getElementById('editPlayerModal'));
//     } catch (e) {
//       console.warn('Could not create bootstrap modal instance', e);
//     }
//   }

//   this.editModal?.show();
// }

// updatePlayer() {
//   const id = this.getId(this.editingPlayer);
//   if (!id) {
//     this.error = 'Invalid player id for update';
//     console.error('updatePlayer: invalid id', this.editingPlayer);
//     return;
//   }

//   // Ensure editingPlayer has canonical numeric ids for both shapes
//   (this.editingPlayer as any).playerId = id;
//   (this.editingPlayer as any).id = id;

//   // --- Normalize types to what backend expects ---
//   // convert numeric-like fields
//   if (this.editingPlayer.age !== undefined && this.editingPlayer.age !== null) {
//     this.editingPlayer.age = Number(this.editingPlayer.age);
//   }
//   if (this.editingPlayer.biddingPrice !== undefined && this.editingPlayer.biddingPrice !== null) {
//     this.editingPlayer.biddingPrice = Number(this.editingPlayer.biddingPrice);
//   }

//   // Team/Game selects sometimes yield "" string for unassigned - convert to null or number
//   const teamRaw = (this.editingPlayer as any).teamId;
//   (this.editingPlayer as any).teamId =
//     teamRaw === '' || teamRaw === null || teamRaw === undefined ? null : Number(teamRaw);

//   const gameRaw = (this.editingPlayer as any).gameId;
//   (this.editingPlayer as any).gameId =
//     gameRaw === '' || gameRaw === null || gameRaw === undefined ? null : Number(gameRaw);

//   // Optional debugging: inspect what will be sent
//   console.log('PUT payload for player update:', {
//     id,
//     payload: this.editingPlayer
//   });

//   // Call service
//   this.playersService.update(id, this.editingPlayer).subscribe({
//     next: (res: any) => {
//       const respId = Number(res?.playerId ?? res?.id ?? id);

//       // Update playersList
//       const index = this.playersList.findIndex(p => this.getId(p) === respId);
//       if (index !== -1) this.playersList[index] = { ...(res as Player) };

//       // Update allPlayers
//       const allIndex = this.allPlayers.findIndex(p => this.getId(p) === respId);
//       if (allIndex !== -1) this.allPlayers[allIndex] = { ...(res as Player) };

//       this.editModal?.hide();
//       console.log('Player updated successfully', res);
//     },
//     error: (err) => {
//       console.error('Update error', err);
//       // show backend message if available
//       const msg = err?.error?.message ?? (err?.message || 'Failed to update player');
//       this.error = msg;
//     }
//   });
// }
// updatePlayer() {
//   const id = this.getId(this.editingPlayer);
//   if (!id) {
//     this.error = 'Invalid player id for update';
//     return;
//   }

//   (this.editingPlayer as any).playerId = id;
//   (this.editingPlayer as any).id = id;

//   // Coerce numeric fields
//   if (this.editingPlayer.age != null) this.editingPlayer.age = Number(this.editingPlayer.age);
//   if (this.editingPlayer.biddingPrice != null) this.editingPlayer.biddingPrice = Number(this.editingPlayer.biddingPrice);

//   // Normalize team/game ids
//   const rawGame = (this.editingPlayer as any).gameId;
//   (this.editingPlayer as any).gameId = rawGame === '' || rawGame === null || rawGame === undefined ? null : Number(rawGame);

//   const rawTeam = (this.editingPlayer as any).teamId;
//   (this.editingPlayer as any).teamId = rawTeam === '' || rawTeam === null || rawTeam === undefined ? null : Number(rawTeam);

//   console.log('PUT payload (to be sent):', this.editingPlayer);

//   this.playersService.update(id, this.editingPlayer).subscribe({
//     next: (res: any) => {
//       // If the backend returns an object use it, otherwise use the editingPlayer as fallback
//       const updated = (res && Object.keys(res).length) ? (res as Player) : this.editingPlayer;
//       const respId = Number(updated?.playerId ?? updated?.id ?? id);

//       const index = this.playersList.findIndex(p => this.getId(p) === respId);
//       if (index !== -1) this.playersList[index] = { ...updated };
//       const allIndex = this.allPlayers.findIndex(p => this.getId(p) === respId);
//       if (allIndex !== -1) this.allPlayers[allIndex] = { ...updated };

//       this.editModal?.hide();
//     },
//     error: (err) => {
//       console.error('Update error', err);
//       this.error = err?.error?.message ?? err?.message ?? 'Failed to update player';
//     }
//   });
// }
updatePlayer() {
  const id = this.getId(this.editingPlayer);
  if (id == null) { this.error = 'Invalid id'; return; }

  // Build a safe payload
  const payload: any = { ...this.editingPlayer };


  payload.id = id;
  payload.playerId = id;


  if (payload.age != null && payload.age !== '') payload.age = Number(payload.age);
  else payload.age = null;

  if (payload.biddingPrice != null && payload.biddingPrice !== '') payload.biddingPrice = Number(payload.biddingPrice);
  else payload.biddingPrice = null;

  
  payload.teamId = (payload.teamId === '' ? null : (payload.teamId == null ? null : Number(payload.teamId)));
  payload.gameId = (payload.gameId === '' ? null : (payload.gameId == null ? null : Number(payload.gameId)));

  
  delete payload.createdAt;
  delete payload.modifiedAt;
  delete payload.createdBy;
  delete payload.someNestedObject;
  
  delete payload.team;
  delete payload.game;

  console.log('Sanitized PUT payload:', JSON.stringify(payload, null, 2));

  this.playersService.update(id, payload).subscribe({
    next: (res: any) => { /* same as before */ },
    error: (err) => { /* use the error handler above to see details */ }
  });
}



  deletePlayer(playerOrId: Player | number) {
    const id = this.getId(playerOrId);
    if (!id) {
      this.error = 'Invalid player id to delete';
      return;
    }
    if (!confirm('Are you sure you want to delete this player?')) return;

    this.playersService.delete(id).subscribe({
      next: () => {
        this.playersList = this.playersList.filter(p => this.getId(p) !== id);
        this.allPlayers = this.allPlayers.filter(p => this.getId(p) !== id);
      },
      error: (err) => {
        console.error('Delete error', err);
        this.error = 'Failed to delete player';
      }
    });
  }
}
