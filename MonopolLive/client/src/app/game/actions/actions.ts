import { Component, computed, inject } from '@angular/core';
import { AuthService } from '../../auth/auth-service';
import { GameStore } from '../game-store';

@Component({
  selector: 'app-actions',
  templateUrl: './actions.html',
  styleUrl: './actions.css',
})
export class Actions {
  readonly store = inject(GameStore);
  private readonly userId = inject(AuthService).user()?.id;

  readonly isMyTurn = computed(() => this.store.game()?.currentPlayerId === this.userId);

  readonly isBankrupt = computed(() =>
    this.store.game()?.players.some((player) => player.userId === this.userId && player.isBankrupt),
  );

  readonly currentName = computed(() => this.nameOf(this.store.game()?.currentPlayerId));

  readonly winnerName = computed(() => this.nameOf(this.store.game()?.winnerId));

  // Polje na kom stoji igrač na potezu.
  readonly currentSpace = computed(() => {
    const game = this.store.game();
    const player = game?.players.find((p) => p.userId === game.currentPlayerId);
    return player && game?.spaces[player.position];
  });

  surrender() {
    if (confirm('Da li sigurno želiš da se predaš?')) this.store.send('Surrender');
  }

  private nameOf(userId: string | null | undefined) {
    return this.store.game()?.players.find((player) => player.userId === userId)?.userName;
  }
}
