import { Component, OnInit, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Actions } from './actions/actions';
import { Board } from './board/board';
import { Chat } from './chat/chat';
import { GameStore } from './game-store';
import { Log } from './log/log';
import { Properties } from './properties/properties';
import { Statistics } from './statistics/statistics';
import { Trade } from './trade/trade';

@Component({
  selector: 'app-game',
  imports: [RouterLink, Board, Actions, Chat, Properties, Trade, Statistics, Log],
  providers: [GameStore],
  templateUrl: './game.html',
  styleUrl: './game.css',
})
export class Game implements OnInit {
  // Id partije iz adrese /game/:id.
  readonly id = input.required<string>();
  readonly store = inject(GameStore);

  ngOnInit() {
    this.store.open(this.id());
  }
}
