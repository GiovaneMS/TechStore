

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { PessoaService, ClienteCreateUpdateDto } from '../../core/services/pessoa.service';

@Component({
  selector: 'app-pessoa-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './pessoa-form.component.html',
  styleUrls: ['./pessoa-form.component.css']
})
export class PessoaFormComponent implements OnInit {
  pessoaForm!: FormGroup;
  isEditMode = false;
  pessoaId: number | null = null;
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private pessoaService: PessoaService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.pessoaForm = this.fb.group({
      nome: ['', Validators.required],
      cpf: ['', [Validators.required, Validators.pattern(/^\d{11}$/)]],
      email: ['', [Validators.required, Validators.email]],
      telefone: ['', Validators.required]
    });

    const id = this.route.snapshot.params['id'];
    if (id) {
      this.isEditMode = true;
      this.pessoaId = +id;
      this.pessoaService.getById(this.pessoaId).subscribe((pessoa: any) => {
        this.pessoaForm.patchValue(pessoa);
      });
    }
  }

  onSubmit(): void {
    if (this.pessoaForm.invalid) {
      return;
    }

    this.errorMessage = null;
    const pessoaData: ClienteCreateUpdateDto = this.pessoaForm.value;

    const operation = this.isEditMode
      ? this.pessoaService.update(this.pessoaId!, pessoaData)
      : this.pessoaService.create(pessoaData);

    operation.subscribe({
      next: () => {
        alert(`Pessoa ${this.isEditMode ? 'atualizada' : 'criada'} com sucesso!`);
        this.router.navigate(['/pessoas']);
      },
      error: (err: any) => {
        this.errorMessage = err.error?.message || 'Ocorreu um erro.';
        console.error(err);
      }
    });
  }
}

