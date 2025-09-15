

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Observable, Subject, merge } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, startWith } from 'rxjs/operators';
import { ProdutoService, ProdutoDto } from '../../core/services/produto.service';

@Component({
  selector: 'app-produto-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './produto-list.component.html',
  styleUrls: ['./produto-list.component.css']
})
export class ProdutoListComponent implements OnInit {
  produtos$!: Observable<ProdutoDto[]>;
  searchControl = new FormControl('');
  private refreshList$ = new Subject<void>();

  constructor(private produtoService: ProdutoService) { }

  ngOnInit(): void {
    const search$ = this.searchControl.valueChanges.pipe(
      startWith(''),
      debounceTime(300),
      distinctUntilChanged()
    );

    const refresh$ = this.refreshList$.pipe(startWith(null));

    this.produtos$ = merge(search$, refresh$).pipe(
      switchMap(() => this.produtoService.getAll(this.searchControl.value || ''))
    );
  }

  deleteProduto(id: number, descricao: string): void {
    if (confirm(`Tem certeza que deseja remover o produto "${descricao}"?`)) {
      this.produtoService.delete(id).subscribe({
        next: () => {
          alert('Produto removido com sucesso!');
          this.refreshList$.next(); 
        },
        error: (err: any) => {
          console.error(err);
          alert(err.error?.message || 'Não foi possível remover o produto.');
        }
      });
    }
  }
}

