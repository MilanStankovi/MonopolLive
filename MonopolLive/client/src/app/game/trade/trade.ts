import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../auth/auth-service';
import { GameStore } from '../game-store';

@Component({
  selector: 'app-trade',
  imports: [FormsModule],
  templateUrl: './trade.html',
  styleUrl: './trade.css',
})
export class Trade {
  readonly store = inject(GameStore);
  readonly userId = inject(AuthService).user()!.id;

  readonly isOpen = signal(false);
  readonly toPlayer = signal('');
  readonly offeredCash = signal(0);
  readonly requestedCash = signal(0);
  readonly offeredSpaces = signal<number[]>([]);
  readonly requestedSpaces = signal<number[]>([]);

  // Ponuda koja čeka odgovor, a u kojoj učestvujem.
  readonly offer = computed(() => {
    const view = this.store.view();
    return view?.role === 'player' ? view.myTrade : null;
  });

  readonly canPropose = computed(() => {
    const game = this.store.game();
    return (
      !!game &&
      game.currentPlayerId === this.userId &&
      !game.isPaused &&
      ['AwaitingRoll', 'TurnFinished'].includes(game.turnPhase)
    );
  });

  readonly partners = computed(
    () =>
      this.store
        .game()
        ?.players.filter((p) => p.userId !== this.userId && !p.isBankrupt && !p.isAway) ?? [],
  );

  open() {
    this.offeredCash.set(0);
    this.requestedCash.set(0);
    this.offeredSpaces.set([]);
    this.choosePartner(this.partners()[0]?.userId ?? '');
    this.isOpen.set(true);
  }

  choosePartner(userId: string) {
    this.toPlayer.set(userId);
    this.requestedSpaces.set([]);
  }

  // Ulice se ne menjaju dok na toj boji ima kuća.
  tradableSpaces(userId: string) {
    const spaces = this.store.game()?.spaces ?? [];
    return spaces.filter(
      (space) =>
        space.ownerId === userId &&
        !spaces.some((s) => s.colorGroup && s.colorGroup === space.colorGroup && s.houses > 0),
    );
  }

  toggle(list: typeof this.offeredSpaces, index: number) {
    list.update((items) =>
      items.includes(index) ? items.filter((item) => item !== index) : [...items, index],
    );
  }

  async propose() {
    await this.store.send('ProposeTrade', {
      toPlayer: this.toPlayer(),
      offeredCash: this.offeredCash(),
      offeredSpaces: this.offeredSpaces(),
      requestedCash: this.requestedCash(),
      requestedSpaces: this.requestedSpaces(),
    });
    if (!this.store.error()) this.isOpen.set(false);
  }

  respond(accept: boolean) {
    this.store.send('RespondToTrade', this.offer()!.id, accept);
  }

  nameOf(userId: string) {
    return this.store.game()?.players.find((player) => player.userId === userId)?.userName;
  }

  // Npr. "Baltic Avenue, Reading Railroad, 100 novca".
  describe(cash: number, spaces: number[]) {
    const parts = spaces.map((index) => this.store.game()!.spaces[index].name);
    if (cash > 0) parts.push(`${cash} novca`);
    return parts.join(', ') || 'ništa';
  }
}
