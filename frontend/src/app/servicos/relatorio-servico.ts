import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../config';
import { RelatorioEstoque } from '../modelos/relatorio';

@Injectable({
  providedIn: 'root',
})
export class RelatorioServico {
  private readonly http = inject(HttpClient);

  estoque(): Observable<RelatorioEstoque> {
    return this.http.get<RelatorioEstoque>(`${API_URL}/relatorio/estoque`);
  }
}
