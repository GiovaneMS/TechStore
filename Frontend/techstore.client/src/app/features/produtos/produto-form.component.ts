

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ProdutoService, ProdutoCreateUpdateDto } from '../../core/services/produto.service';

@Component({
  selector: 'app-produto-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './produto-form.component.html',
  styleUrls: ['./produto-form.component.css']
})
export class ProdutoFormComponent implements OnInit {
  produtoForm: FormGroup;
  isEditMode = false;
  produtoId: number | null = null;
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private produtoService: ProdutoService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.produtoForm = this.fb.group({
      descricao: ['', Validators.required],
      descricaoTecnica: ['', Validators.required],
      valor: [null, [Validators.required, Validators.min(0)]]
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    if (id) {
      this.isEditMode = true;
      this.produtoId = +id;
      this.produtoService.getById(this.produtoId).subscribe((produto: any) => {
        this.produtoForm.patchValue(produto);
      });
    }
  }

  onSubmit(): void {
    if (this.produtoForm.invalid) {
      return;
    }

    this.errorMessage = null;
    const produtoData: ProdutoCreateUpdateDto = this.produtoForm.value;

    const operation = this.isEditMode
      ? this.produtoService.update(this.produtoId!, produtoData)
      : this.produtoService.create(produtoData);

    operation.subscribe({
      next: () => {
        alert(`Produto ${this.isEditMode ? 'atualizado' : 'criado'} com sucesso!`);
        this.router.navigate(['/produtos']);
      },
      error: (err: any) => {
        this.errorMessage = err.error?.message || 'Ocorreu um erro.';
        console.error(err);
      }
    });
  }
}

