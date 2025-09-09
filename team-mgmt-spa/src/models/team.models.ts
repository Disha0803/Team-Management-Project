import { Player } from "./player.models";

//export interface Team { id: number; name: string; maximumBudget: number; }
export interface Team {
  id: number; name: string; maximumBudget: number;
  mode: 'Rest'|'Practice'|'Match'; scheduledAt?: string | null; gameId: number;
   players?: Player[];
}