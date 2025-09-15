

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Observable, Subject, merge } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, startWith } from 'rxjs/operators';
import { PessoaService, ClienteDto } from '../../core/services/pessoa.service';

@Component({
  selector: 'app-pessoa-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './pessoa-list.component.html',
  styleUrls: ['./pessoa-list.component.css']
})
export class PessoaListComponent implements OnInit {
  pessoas$!: Observable<ClienteDto[]>;
  searchControl = new FormControl('');
  private refreshList$ = new Subject<void>();

  constructor(private pessoaService: PessoaService) { }

  ngOnInit(): void {
    const search$ = this.searchControl.valueChanges.pipe(
      startWith(''),
      debounceTime(300),
      distinctUntilChanged()
    );

    const refresh$ = this.refreshList$.pipe(startWith(null));

    this.pessoas$ = merge(search$, refresh$).pipe(
      switchMap(() => this.pessoaService.getAll(this.searchControl.value || ''))
    );
  }

  deletePessoa(id: number, nome: string): void {
    if (confirm(`Tem certeza que deseja remover a pessoa "${nome}"?`)) {
      this.pessoaService.delete(id).subscribe({
        next: () => {
          alert('Pessoa removida com sucesso!');
          this.refreshList$.next(); 
        },
        error: (err: any) => {
          console.error(err);
          alert(err.error?.message || 'Não foi possível remover a pessoa.');
        }
      });
    }
  }
}

