

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Observable, Subject, merge } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, startWith } from 'rxjs/operators';
import { UsuarioService, UserDto } from '../../core/services/usuario.service';

@Component({
  selector: 'app-usuario-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './usuario-list.component.html',
  styleUrls: ['./usuario-list.component.css']
})
export class UsuarioListComponent implements OnInit {
  usuarios$!: Observable<UserDto[]>;
  searchControl = new FormControl('');
  private refreshList$ = new Subject<void>();

  constructor(private usuarioService: UsuarioService) { }

  ngOnInit(): void {
    const search$ = this.searchControl.valueChanges.pipe(
      startWith(''),
      debounceTime(300),
      distinctUntilChanged()
    );

    const refresh$ = this.refreshList$.pipe(startWith(null));

    this.usuarios$ = merge(search$, refresh$).pipe(
      switchMap(() => this.usuarioService.getAll(this.searchControl.value || ''))
    );
  }

  deleteUsuario(id: number, nome: string): void {
    if (confirm(`Tem certeza que deseja remover o usuário "${nome}"?`)) {
      this.usuarioService.delete(id).subscribe({
        next: () => {
          alert('Usuário removido com sucesso!');
          this.refreshList$.next();
        },
        error: (err: any) => {
          console.error(err);
          alert(err.error?.message || 'Não foi possível remover o usuário.');
        }
      });
    }
  }
}

