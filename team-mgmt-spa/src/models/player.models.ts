export interface Player {
  playerId: number; 
  id?: number;
  name: string; 
  age: number; 
  category: string;
  biddingPrice: number; 
  teamId?: number | null; 
  gameId?: number | null; 
  status: string;
  
}

export interface RawPlayerFromApi {
  playerId?: number;
  id?: number;
  name?: string;
  userName?: string;
  username?: string;
  displayName?: string;
  age?: number;
  category?: string;
  biddingPrice?: number;
  teamId?: number | null;
  gameId?: number | null;
  status?: string;
  // any other server-provided fields
}

export interface Team {
  id: number;
  name?: string;
  mode?: string;
  scheduledAt?: string | Date;
  players?: Player[];
}