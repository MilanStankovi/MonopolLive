import { Component, computed, input } from '@angular/core';
import { GameState, PlayerStats } from '../../games/game-models';

@Component({
  selector: 'app-statistics',
  templateUrl: './statistics.html',
  styleUrl: './statistics.css',
})
export class Statistics {
  readonly game = input.required<GameState>();
  readonly statistics = input.required<PlayerStats[]>();

  // Prvi je igrač sa najviše novca i polja zajedno.
  readonly rows = computed(() =>
    this.statistics()
      .map((stats) => ({
        ...stats,
        userName: this.game().players.find((player) => player.userId === stats.userId)?.userName,
        total: stats.cash + stats.propertyValue,
      }))
      .sort((a, b) => b.total - a.total),
  );
}
