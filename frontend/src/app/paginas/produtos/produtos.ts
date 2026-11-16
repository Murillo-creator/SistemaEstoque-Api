import { CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { map } from 'rxjs';
import { Categoria } from '../../modelos/categoria';
import { Produto, ProdutoEntrada } from '../../modelos/produto';
import { CategoriaServico } from '../../servicos/categoria-servico';
import { ProdutoServico } from '../../servicos/produto-servico';
import { extrairMensagens } from '../../utilitarios/erros';

@Component({
  selector: 'app-produtos',
  imports: [FormsModule, CurrencyPipe],
  templateUrl: './produtos.html',
  styleUrl: './produtos.css',
})
export class Produtos implements OnInit {
  private readonly produtoServico = inject(ProdutoServico);
  private readonly categoriaServico = inject(CategoriaServico);

  protected readonly produtos = signal<Produto[]>([]);
  protected readonly categorias = signal<Categoria[]>([]);
  protected readonly filtroCategoriaId = signal<number | null>(null);

  protected readonly editandoId = signal<number | null>(null);
  protected readonly nome = signal('');
  protected readonly preco = signal<number | null>(null);
  protected readonly quantidadeEstoque = signal<number | null>(0);
  protected readonly categoriaId = signal<number | null>(null);

  protected readonly erros = signal<string[]>([]);
  protected readonly sucesso = signal('');

  ngOnInit(): void {
    // O select do formulário é carregado dinamicamente a partir das categorias da API
    this.categoriaServico.listar().subscribe({
      next: (lista) => this.categorias.set(lista),
      error: (erro) => this.erros.set(extrairMensagens(erro)),
    });

    this.carregar();
  }

  protected carregar(): void {
    this.produtoServico.listar(this.filtroCategoriaId()).subscribe({
      next: (lista) => this.produtos.set(lista),
      error: (erro) => this.erros.set(extrairMensagens(erro)),
    });
  }

  protected filtrar(categoriaId: number | null): void {
    this.filtroCategoriaId.set(categoriaId);
    this.carregar();
  }

  protected salvar(): void {
    this.erros.set([]);
    this.sucesso.set('');

    const dados: ProdutoEntrada = {
      nome: this.nome(),
      preco: this.preco() ?? 0,
      quantidadeEstoque: this.quantidadeEstoque() ?? 0,
      categoriaId: this.categoriaId() ?? 0,
    };

    const id = this.editandoId();

    const requisicao =
      id === null
        ? this.produtoServico.cadastrar(dados).pipe(map(() => 'Produto cadastrado com sucesso'))
        : this.produtoServico.atualizar(id, dados).pipe(map(() => 'Produto atualizado com sucesso'));

    requisicao.subscribe({
      next: (mensagem) => {
        this.sucesso.set(mensagem);
        this.cancelar();
        this.carregar();
      },
      error: (erro) => this.erros.set(extrairMensagens(erro)),
    });
  }

  protected editar(produto: Produto): void {
    this.erros.set([]);
    this.sucesso.set('');
    this.editandoId.set(produto.id);
    this.nome.set(produto.nome);
    this.preco.set(produto.preco);
    this.quantidadeEstoque.set(produto.quantidadeEstoque);
    this.categoriaId.set(produto.categoriaId);
  }

  protected cancelar(): void {
    this.editandoId.set(null);
    this.nome.set('');
    this.preco.set(null);
    this.quantidadeEstoque.set(0);
    this.categoriaId.set(null);
  }

  protected remover(produto: Produto): void {
    if (!confirm(`Excluir o produto "${produto.nome}"?`)) {
      return;
    }

    this.erros.set([]);
    this.sucesso.set('');

    this.produtoServico.remover(produto.id).subscribe({
      next: () => {
        this.sucesso.set('Produto excluído com sucesso');
        this.carregar();
      },
      error: (erro) => this.erros.set(extrairMensagens(erro)),
    });
  }
}
