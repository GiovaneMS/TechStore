

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Observable } from 'rxjs';
import { PedidoService, PedidoCreateDto } from '../../core/services/pedido.service';
import { PessoaService, ClienteDto } from '../../core/services/pessoa.service';
import { ProdutoService, ProdutoDto } from '../../core/services/produto.service';

@Component({
  selector: 'app-pedido-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './pedido-form.component.html',
  styleUrls: ['./pedido-form.component.css']
})
export class PedidoFormComponent implements OnInit {
  pedidoForm: FormGroup;
  clientes$!: Observable<ClienteDto[]>;
  produtos$!: Observable<ProdutoDto[]>;
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private pedidoService: PedidoService,
    private pessoaService: PessoaService,
    private produtoService: ProdutoService,
    private router: Router
  ) {
    this.pedidoForm = this.fb.group({
      clienteId: [null, Validators.required],
      itens: this.fb.array([], [Validators.required, Validators.minLength(1)])
    });
  }

  ngOnInit(): void {
    this.clientes$ = this.pessoaService.getAll();
    this.produtos$ = this.produtoService.getAll();
    this.addItem();
  }

  get itens(): FormArray {
    return this.pedidoForm.get('itens') as FormArray;
  }

  createItemFormGroup(): FormGroup {
    return this.fb.group({
      produtoId: [null, Validators.required],
      quantidade: [1, [Validators.required, Validators.min(1)]],
      desconto: [0, [Validators.required, Validators.min(0)]]
    });
  }

  addItem(): void {
    this.itens.push(this.createItemFormGroup());
  }

  removeItem(index: number): void {
    this.itens.removeAt(index);
  }

  onSubmit(): void {
    if (this.pedidoForm.invalid) {
      this.pedidoForm.markAllAsTouched();
      return;
    }

    this.errorMessage = null;
    const pedidoData: PedidoCreateDto = this.pedidoForm.value;

    this.pedidoService.create(pedidoData).subscribe({
      next: (newPedido: any) => {
        alert(`Pedido #${newPedido.id} criado com sucesso!`);
        this.router.navigate(['/comercial', newPedido.id]);
      },
      error: (err: any) => {
        this.errorMessage = err.error?.message || 'Ocorreu um erro ao criar o pedido.';
        console.error(err);
      }
    });
  }
}

