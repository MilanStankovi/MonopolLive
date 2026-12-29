import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../auth/auth-service';
import { GameSummary } from '../games/game-models';
import { GamesService } from '../games/games-service';

@Component({
  selector: 'app-lobby',
  imports: [FormsModule],
  templateUrl: './lobby.html',
  styleUrl: './lobby.css',
})
export class Lobby {
  private readonly gamesService = inject(GamesService);
  private readonly router = inject(Router);
  readonly auth = inject(AuthService);

  readonly games = signal<GameSummary[]>([]);
  readonly maxPlayers = signal(4);
  readonly startCash = signal(1500);
  readonly error = signal('');

  constructor() {
    this.refresh();
    // Spisak se osvežava na 3 sekunde, dok je stranica otvorena.
    const timer = setInterval(() => this.refresh(), 3000);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }

  create() {
    return this.run(async () => {
      const gameId = await this.gamesService.create(this.maxPlayers(), this.startCash());
      await this.router.navigate(['/game', gameId]);
    });
  }

  join(gameId: string, asSpectator: boolean) {
    return this.run(async () => {
      await this.gamesService.join(gameId, asSpectator);
      await this.router.navigate(['/game', gameId]);
    });
  }

  logout() {
    this.auth.logout();
    this.router.navigateByUrl('/login');
  }

  private refresh() {
    return this.run(async () => this.games.set(await this.gamesService.list()));
  }

  private async run(action: () => Promise<unknown>) {
    try {
      await action();
      this.error.set('');
    } catch (error) {
      const message = error instanceof HttpErrorResponse ? error.error?.message : null;
      this.error.set(message ?? 'Server trenutno nije dostupan.');
    }
  }
}
