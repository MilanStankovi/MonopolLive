import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
 
interface User {
  id: string;
  name: string;
}
 
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
 
  // sessionStorage važi za jednu karticu, pa u dve kartice mogu da budu dva igrača.
  readonly token = signal(sessionStorage.getItem('token'));
  readonly user = computed(() => readUser(this.token()));
 
  async register(userName: string, email: string, password: string) {
    await firstValueFrom(this.http.post('/api/auth/register', { userName, email, password }));
  }
 
  async login(userName: string, password: string) {
    const response = await firstValueFrom(
      this.http.post<{ token: string }>('/api/auth/login', { userName, password }),
    );
    sessionStorage.setItem('token', response.token);
    this.token.set(response.token);
  }
 
  logout() {
    sessionStorage.removeItem('token');
    this.token.set(null);
  }
}
 
// Id i ime korisnika pišu u srednjem delu tokena.
function readUser(token: string | null): User | null {
  if (!token) return null;
 
  const base64 = token.split('.')[1].replaceAll('-', '+').replaceAll('_', '/');
  const bytes = Uint8Array.from(atob(base64), (char) => char.charCodeAt(0));
  const claims = JSON.parse(new TextDecoder().decode(bytes));
  return { id: claims.sub, name: claims.name };
}
 