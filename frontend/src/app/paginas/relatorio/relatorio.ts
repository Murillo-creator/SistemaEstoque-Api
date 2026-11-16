import { CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { RelatorioEstoque } from '../../modelos/relatorio';
import { RelatorioServico } from '../../servicos/relatorio-servico';
import { extrairMensagens } from '../../utilitarios/erros';

@Component({
  selector: 'app-relatorio',
  imports: [CurrencyPipe],
  templateUrl: './relatorio.html',
  styleUrl: './relatorio.css',
})
export class Relatorio implements OnInit {
  private readonly relatorioServico = inject(RelatorioServico);

  protected readonly relatorio = signal<RelatorioEstoque | null>(null);
  protected readonly erros = signal<string[]>([]);

  ngOnInit(): void {
    this.relatorioServico.estoque().subscribe({
      next: (dados) => this.relatorio.set(dados),
      error: (erro) => this.erros.set(extrairMensagens(erro)),
    });
  }
}
