import { Player } from './player.models';
import { Game } from './game.models';
import { Team } from './team.models';

export interface PlayerJoinRequest {
  requestId: number;
  playerId: number;
  gameId: number;
  teamId?: number | null;
  status: string;
  requestedAt: string;
  decidedAt?: string | null;

  // Optional navigation props (if backend .Include(...) returns them)
  player?: Player;
  game?: Game;
  team?: Team;
}
