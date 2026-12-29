import { Routes } from '@angular/router';
import { authGuard } from './auth/auth-guard';
import { Game } from './game/game';
import { Lobby } from './lobby/lobby';
import { Login } from './login/login';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'lobby', component: Lobby, canActivate: [authGuard] },
  { path: 'game/:id', component: Game, canActivate: [authGuard] },
  { path: '**', redirectTo: 'lobby' },
];