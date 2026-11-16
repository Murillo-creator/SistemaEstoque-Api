import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../config';
import { Produto, ProdutoEntrada } from '../modelos/produto';

@Injectable({
  providedIn: 'root',
})
export class ProdutoServico {
  private readonly http = inject(HttpClient);
  private readonly url = `${API_URL}/produto`;

  listar(categoriaId?: number | null): Observable<Produto[]> {
    let params = new HttpParams();

    if (categoriaId) {
      params = params.set('categoriaId', categoriaId);
    }

    return this.http.get<Produto[]>(this.url, { params });
  }

  cadastrar(produto: ProdutoEntrada): Observable<Produto> {
    return this.http.post<Produto>(this.url, produto);
  }

  atualizar(id: number, produto: ProdutoEntrada): Observable<Produto> {
    return this.http.put<Produto>(`${this.url}/${id}`, produto);
  }

  remover(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
