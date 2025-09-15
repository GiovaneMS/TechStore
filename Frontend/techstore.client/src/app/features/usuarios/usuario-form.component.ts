

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { UsuarioService, UserCreateDto, UserUpdateDto } from '../../core/services/usuario.service';

@Component({
  selector: 'app-usuario-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './usuario-form.component.html',
  styleUrls: ['./usuario-form.component.css']
})
export class UsuarioFormComponent implements OnInit {
  usuarioForm!: FormGroup;
  isEditMode = false;
  usuarioId: number | null = null;
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private usuarioService: UsuarioService,
    private router: Router,
    private route: ActivatedRoute
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    if (id) {
      this.isEditMode = true;
      this.usuarioId = +id;
    }

    this.initForm();

    if (this.isEditMode) {
      this.usuarioService.getById(this.usuarioId!).subscribe((user: any) => {
        this.usuarioForm.patchValue(user);
      });
    }
  }

  initForm() {
    this.usuarioForm = this.fb.group({
      nome: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      cpf: ['', [Validators.required, Validators.pattern(/^\d{11}$/)]],
      dataNascimento: ['', Validators.required]
    });

    if (!this.isEditMode) {
      this.usuarioForm.addControl('password', this.fb.control('', [Validators.required, Validators.minLength(6)]));
    }
  }

  onSubmit(): void {
    if (this.usuarioForm.invalid) {
      return;
    }

    this.errorMessage = null;

    const operation = this.isEditMode
      ? this.usuarioService.update(this.usuarioId!, this.usuarioForm.value as UserUpdateDto)
      : this.usuarioService.create(this.usuarioForm.value as UserCreateDto);

    operation.subscribe({
      next: () => {
        alert(`Usuário ${this.isEditMode ? 'atualizado' : 'criado'} com sucesso!`);
        this.router.navigate(['/usuarios']);
      },
      error: (err: any) => {
        this.errorMessage = err.error?.message || 'Ocorreu um erro.';
        console.error(err);
      }
    });
  }
}

