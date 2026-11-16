import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { API_URL } from '../config';

interface RespostaLogin {
  token: string;
}

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private readonly http = inject(HttpClient);
  private readonly chaveStorage = 'api-estoque.token';

  // O token fica em um signal para que menu e telas reajam ao login/logout
  private readonly token = signal<string | null>(localStorage.getItem(this.chaveStorage));

  login(login: string, senha: string): Observable<RespostaLogin> {
    return this.http.post<RespostaLogin>(`${API_URL}/auth/login`, { login, senha }).pipe(
      tap((resposta) => {
        localStorage.setItem(this.chaveStorage, resposta.token);
        this.token.set(resposta.token);
      }),
    );
  }

  logout(): void {
    localStorage.removeItem(this.chaveStorage);
    this.token.set(null);
  }

  obterToken(): string | null {
    return this.token();
  }

  estaAutenticado(): boolean {
    const token = this.token();
    return token !== null && !this.expirou(token);
  }

  // Lê o campo "exp" (em segundos) do payload do JWT
  private expirou(token: string): boolean {
    try {
      const payload = JSON.parse(atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')));
      return typeof payload.exp === 'number' && payload.exp * 1000 <= Date.now();
    } catch {
      return true;
    }
  }
}
