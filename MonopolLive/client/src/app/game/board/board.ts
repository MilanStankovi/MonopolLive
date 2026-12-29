import { Component, input } from '@angular/core';
import { GameState, Space } from '../../games/game-models';

const GROUP_COLORS: Record<string, string> = {
  Brown: '#8b5a3c',
  LightBlue: '#9bd3ea',
  Pink: '#d6549a',
  Orange: '#ee8f2d',
  Red: '#d8342b',
  Yellow: '#f0cf2e',
  Green: '#2f9e55',
  DarkBlue: '#2456a6',
};

const PLAYER_COLORS = ['#c62828', '#1565c0', '#6a1b9a', '#ef6c00', '#00695c', '#4e342e'];

@Component({
  selector: 'app-board',
  templateUrl: './board.html',
  styleUrl: './board.css',
})
export class Board {
  readonly game = input.required<GameState>();

  // Tabla je mreža 11x11, a polja idu ukrug od donjeg desnog ugla.
  row({ index }: Space) {
    if (index <= 10) return 11;
    if (index <= 20) return 21 - index;
    if (index <= 30) return 1;
    return index - 29;
  }

  column({ index }: Space) {
    if (index <= 10) return 11 - index;
    if (index <= 20) return 1;
    if (index <= 30) return index - 19;
    return 11;
  }

  groupColor(space: Space) {
    return space.colorGroup ? GROUP_COLORS[space.colorGroup] : null;
  }

  playerColor(userId: string | null) {
    const index = this.game().players.findIndex((player) => player.userId === userId);
    return index < 0 ? null : PLAYER_COLORS[index];
  }

  playersOn(space: Space) {
    return this.game().players.filter(
      (player) => player.position === space.index && !player.isBankrupt,
    );
  }

  houses({ houses }: Space) {
    return houses === 5 ? 'Hotel' : '⌂'.repeat(houses);
  }
}
