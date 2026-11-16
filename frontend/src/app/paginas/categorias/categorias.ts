import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { map } from 'rxjs';
import { Categoria } from '../../modelos/categoria';
import { CategoriaServico } from '../../servicos/categoria-servico';
import { extrairMensagens } from '../../utilitarios/erros';

@Component({
  selector: 'app-categorias',
  imports: [FormsModule],
  templateUrl: './categorias.html',
  styleUrl: './categorias.css',
})
export class Categorias implements OnInit {
  private readonly categoriaServico = inject(CategoriaServico);

  protected readonly categorias = signal<Categoria[]>([]);
  protected readonly editandoId = signal<number | null>(null);
  protected readonly nome = signal('');
  protected readonly descricao = signal('');
  protected readonly erros = signal<string[]>([]);
  protected readonly sucesso = signal('');

  ngOnInit(): void {
    this.carregar();
  }

  protected carregar(): void {
    this.categoriaServico.listar().subscribe({
      next: (lista) => this.categorias.set(lista),
      error: (erro) => this.erros.set(extrairMensagens(erro)),
    });
  }

  protected salvar(): void {
    this.erros.set([]);
    this.sucesso.set('');

    const dados = { nome: this.nome(), descricao: this.descricao() || null };
    const id = this.editandoId();

    const requisicao =
      id === null
        ? this.categoriaServico.cadastrar(dados).pipe(map(() => 'Categoria cadastrada com sucesso'))
        : this.categoriaServico.atualizar(id, dados).pipe(map(() => 'Categoria atualizada com sucesso'));

    requisicao.subscribe({
      next: (mensagem) => {
        this.sucesso.set(mensagem);
        this.cancelar();
        this.carregar();
      },
      error: (erro) => this.erros.set(extrairMensagens(erro)),
    });
  }

  protected editar(categoria: Categoria): void {
    this.erros.set([]);
    this.sucesso.set('');
    this.editandoId.set(categoria.id);
    this.nome.set(categoria.nome);
    this.descricao.set(categoria.descricao ?? '');
  }

  protected cancelar(): void {
    this.editandoId.set(null);
    this.nome.set('');
    this.descricao.set('');
  }

  protected remover(categoria: Categoria): void {
    if (!confirm(`Excluir a categoria "${categoria.nome}"?`)) {
      return;
    }

    this.erros.set([]);
    this.sucesso.set('');

    this.categoriaServico.remover(categoria.id).subscribe({
      next: () => {
        this.sucesso.set('Categoria excluída com sucesso');
        this.carregar();
      },
      error: (erro) => this.erros.set(extrairMensagens(erro)),
    });
  }
}
