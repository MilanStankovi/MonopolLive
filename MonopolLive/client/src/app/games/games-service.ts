import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { GameSummary, GameView } from './game-models';

@Injectable({ providedIn: 'root' })
export class GamesService {
  private readonly http = inject(HttpClient);

  list() {
    return firstValueFrom(this.http.get<GameSummary[]>('/api/games'));
  }

  get(gameId: string) {
    return firstValueFrom(this.http.get<GameView>(`/api/games/${gameId}`));
  }

  async create(maxPlayers: number, startCash: number) {
    const response = await firstValueFrom(
      this.http.post<{ gameId: string }>('/api/games', { maxPlayers, startCash }),
    );
    return response.gameId;
  }

  async join(gameId: string, asSpectator: boolean) {
    await firstValueFrom(this.http.post(`/api/games/${gameId}/join`, { asSpectator }));
  }
}
