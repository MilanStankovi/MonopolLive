import { Component, ElementRef, afterRenderEffect, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { GameStore } from '../game-store';

@Component({
  selector: 'app-chat',
  imports: [FormsModule],
  templateUrl: './chat.html',
  styleUrl: './chat.css',
})
export class Chat {
  readonly store = inject(GameStore);
  readonly text = signal('');
  private readonly list = viewChild.required<ElementRef<HTMLElement>>('list');

  constructor() {
    // Kad stigne nova poruka, spusti se na dno.
    afterRenderEffect(() => {
      this.store.messages();
      const list = this.list().nativeElement;
      list.scrollTop = list.scrollHeight;
    });
  }

  send() {
    const text = this.text().trim();
    if (!text) return;
    this.store.sendChat(text);
    this.text.set('');
  }

  // Ime čitamo iz partije, a ne iz poruke, da niko ne bi mogao da se lažno predstavi.
  nameOf(userId: string) {
    const player = this.store.game()?.players.find((p) => p.userId === userId);
    return player?.userName ?? 'posmatrač';
  }
}
