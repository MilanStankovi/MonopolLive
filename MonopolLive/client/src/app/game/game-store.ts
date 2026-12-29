import { Injectable, OnDestroy, computed, inject, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { Client } from '@stomp/stompjs';
import { AuthService } from '../auth/auth-service';
import { GameView } from '../games/game-models';
import { GamesService } from '../games/games-service';

const BROKER_URL = 'ws://localhost:15674/ws';

export interface ChatMessage {
  userId: string;
  text: string;
}

// Događaj koji server objavi na RabbitMQ. Sadržaj (payload) zavisi od vrste događaja.
export interface GameEvent {
  sequence: number;
  type: string;
  playerId: string;
  payload: Record<string, any> | null;
}

// Čuva stanje otvorene partije. Poteze šalje serveru, a o promenama sluša RabbitMQ.
@Injectable()
export class GameStore implements OnDestroy {
  private readonly auth = inject(AuthService);
  private readonly games = inject(GamesService);
  private hub?: HubConnection;
  private broker?: Client;
  private gameId = '';

  readonly view = signal<GameView | null>(null);
  readonly game = computed(() => this.view()?.game);
  readonly error = signal('');
  readonly messages = signal<ChatMessage[]>([]);
  readonly events = signal<GameEvent[]>([]);
  readonly chatConnected = signal(false);

  async open(gameId: string) {
    this.gameId = gameId;
    this.connectBroker();

    this.hub = new HubConnectionBuilder()
      .withUrl('/hubs/game', { accessTokenFactory: () => this.auth.token() ?? '' })
      .withAutomaticReconnect()
      .build();
    this.hub.onreconnected(() => this.send('Enter'));

    await this.run(() => this.hub!.start());
    await this.send('Enter');
    await this.refresh();
  }

  // Poziva metodu iz GameHub-a, npr. send('RollDice').
  send(method: string, ...args: unknown[]) {
    return this.run(() => this.hub!.invoke(method, this.gameId, ...args));
  }

  // Čet ide pravo na RabbitMQ, bez servera. Broker proverava da je user-id zaista naš.
  sendChat(text: string) {
    this.broker!.publish({
      destination: `/exchange/chat/game.${this.gameId}`,
      headers: { 'user-id': this.auth.user()!.id },
      body: text,
    });
  }

  ngOnDestroy() {
    this.hub?.stop();
    this.broker?.deactivate();
  }

  private connectBroker() {
    this.broker = new Client({
      brokerURL: BROKER_URL,
      connectHeaders: { login: this.auth.user()!.id, passcode: this.auth.token()! },
      onConnect: () => {
        this.broker!.subscribe(`/exchange/game.events/game.${this.gameId}`, ({ body }) => {
          this.events.update((events) => [...events, JSON.parse(body)]);
          this.refresh();
        });
        this.broker!.subscribe(`/exchange/chat/game.${this.gameId}`, ({ headers, body }) => {
          const userId = headers['user-id'];
          if (userId) this.messages.update((messages) => [...messages, { userId, text: body }]);
        });
        this.chatConnected.set(true);
        this.refresh();
      },
      onWebSocketClose: () => this.chatConnected.set(false),
    });
    this.broker.activate();
  }

  // Događaj javlja šta se desilo, a novo stanje za svoju ulogu tražimo od servera.
  private async refresh() {
    const view = await this.games.get(this.gameId).catch(() => null);
    const current = this.game();
    if (view && (!current || view.game.version >= current.version)) this.view.set(view);
  }

  private async run(action: () => Promise<unknown>) {
    try {
      await action();
      this.error.set('');
    } catch (error) {
      const message = error instanceof Error ? error.message : '';
      this.error.set(
        message.includes('HubException: ')
          ? message.split('HubException: ')[1]
          : 'Nema veze sa serverom.',
      );
    }
  }
}
