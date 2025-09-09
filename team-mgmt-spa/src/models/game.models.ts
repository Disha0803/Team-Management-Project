export interface Game {
  gameId: number;
  name: string;
  coachId?: string;
  teams: Team[];
}

export interface Team {
  id: number;
  name: string;
  maximumBudget: number;
  mode: 'Rest' | 'Practice' | 'Match';
  scheduledAt?: string | null;
}
