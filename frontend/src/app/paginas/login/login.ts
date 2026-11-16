import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../../servicos/auth';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private readonly authService = inject(Auth);
  private readonly router = inject(Router);

  protected readonly login = signal('');
  protected readonly senha = signal('');
  protected readonly mensagemErro = signal('');

  protected entrar(): void {
    this.mensagemErro.set('');

    this.authService.login(this.login(), this.senha()).subscribe({
      next: () => this.router.navigate(['/produtos']),
      error: () => this.mensagemErro.set('Login ou senha inválido'),
    });
  }
}
