// Oblik podataka koje šalje server, isti kao DTO klase u MonopolLive.Application/Views.
export interface GameSummary {
  gameId: string;
  hostName: string;
  playerCount: number;
  maxPlayers: number;
  status: 'Lobby' | 'InProgress' | 'Finished';
}

export interface Player {
  userId: string;
  userName: string;
  position: number;
  inJail: boolean;
  isBankrupt: boolean;
  isAway: boolean;
}

export interface Space {
  index: number;
  name: string;
  kind: string;
  colorGroup: string | null;
  price: number | null;
  ownerId: string | null;
  houses: number;
  isMortgaged: boolean;
}

export interface GameState {
  gameId: string;
  status: 'Lobby' | 'InProgress' | 'Finished';
  maxPlayers: number;
  startCash: number;
  isPaused: boolean;
  turnPhase: string;
  currentPlayerId: string | null;
  lastRoll: number;
  winnerId: string | null;
  version: number;
  players: Player[];
  spaces: Space[];
}

export interface Debt {
  amount: number;
  creditorId: string | null;
}

export interface TradeOffer {
  id: string;
  fromPlayer: string;
  toPlayer: string;
  offeredCash: number;
  offeredSpaces: number[];
  requestedCash: number;
  requestedSpaces: number[];
}

export interface PlayerStats {
  userId: string;
  cash: number;
  propertyValue: number;
  houses: number;
}

// Server šalje jedan od tri prikaza, a polje "role" kaže koji.
export type GameView =
  | { role: 'host'; game: GameState; canStart: boolean; spectators: string[] }
  | {
      role: 'player';
      game: GameState;
      myCash: number;
      myJailCards: number;
      myDebt: Debt | null;
      myTrade: TradeOffer | null;
    }
  | { role: 'spectator'; game: GameState; statistics: PlayerStats[] };
