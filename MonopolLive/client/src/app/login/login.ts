import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../auth/auth-service';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly isRegistration = signal(false);
  readonly userName = signal('');
  readonly email = signal('');
  readonly password = signal('');
  readonly error = signal('');

  toggle() {
    this.isRegistration.update((value) => !value);
    this.error.set('');
  }

  async submit() {
    this.error.set('');
    try {
      if (this.isRegistration())
        await this.auth.register(this.userName(), this.email(), this.password());

      await this.auth.login(this.userName(), this.password());
      await this.router.navigateByUrl('/lobby');
    } catch (error) {
      const message = error instanceof HttpErrorResponse ? error.error?.message : null;
      this.error.set(message ?? 'Nešto nije u redu. Proveri podatke i da li je server pokrenut.');
    }
  }
}
