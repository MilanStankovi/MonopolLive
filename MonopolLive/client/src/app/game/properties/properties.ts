import { Component, computed, inject } from '@angular/core';
import { AuthService } from '../../auth/auth-service';
import { Space } from '../../games/game-models';
import { GameStore } from '../game-store';

const HOTEL = 5;

@Component({
  selector: 'app-properties',
  templateUrl: './properties.html',
  styleUrl: './properties.css',
})
export class Properties {
  readonly store = inject(GameStore);
  private readonly userId = inject(AuthService).user()?.id;

  readonly mySpaces = computed(
    () => this.store.game()?.spaces.filter((space) => space.ownerId === this.userId) ?? [],
  );

  readonly myCash = computed(() => {
    const view = this.store.view();
    return view?.role === 'player' ? view.myCash : 0;
  });

  // Prodaja i hipoteka donose novac, pa su dozvoljene i dok igrač plaća dug.
  readonly canSell = computed(() =>
    this.isMyPhase('AwaitingRoll', 'AwaitingDecision', 'PayingDebt', 'TurnFinished'),
  );
  readonly canBuy = computed(() => this.isMyPhase('AwaitingRoll', 'TurnFinished'));

  // Kuće se grade i prodaju ravnomerno na svim ulicama iste boje.
  showBuild(space: Space) {
    const group = this.groupOf(space);
    return (
      group.length > 0 &&
      group.every((s) => s.ownerId === this.userId && !s.isMortgaged && s.houses >= space.houses) &&
      space.houses < HOTEL
    );
  }

  showSell(space: Space) {
    return space.houses > 0 && this.groupOf(space).every((s) => s.houses <= space.houses);
  }

  showMortgage(space: Space) {
    return !space.isMortgaged && this.groupOf(space).every((s) => s.houses === 0);
  }

  // Cene su iste kao u domenu na serveru, a server ih svakako sam obračunava.
  housePrice(space: Space) {
    return 50 * (Math.floor(space.index / 10) + 1);
  }

  mortgageValue(space: Space) {
    return space.price! / 2;
  }

  unmortgageCost(space: Space) {
    return Math.ceil((this.mortgageValue(space) * 11) / 10);
  }

  private groupOf(space: Space) {
    if (!space.colorGroup) return [];
    return this.store.game()!.spaces.filter((s) => s.colorGroup === space.colorGroup);
  }

  private isMyPhase(...phases: string[]) {
    const game = this.store.game();
    return (
      !!game &&
      game.currentPlayerId === this.userId &&
      !game.isPaused &&
      phases.includes(game.turnPhase)
    );
  }
}
