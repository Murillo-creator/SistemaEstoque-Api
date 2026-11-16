import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../config';
import { Categoria, CategoriaEntrada } from '../modelos/categoria';

@Injectable({
  providedIn: 'root',
})
export class CategoriaServico {
  private readonly http = inject(HttpClient);
  private readonly url = `${API_URL}/categoria`;

  listar(): Observable<Categoria[]> {
    return this.http.get<Categoria[]>(this.url);
  }

  cadastrar(categoria: CategoriaEntrada): Observable<Categoria> {
    return this.http.post<Categoria>(this.url, categoria);
  }

  atualizar(id: number, categoria: CategoriaEntrada): Observable<Categoria> {
    return this.http.put<Categoria>(`${this.url}/${id}`, categoria);
  }

  remover(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
