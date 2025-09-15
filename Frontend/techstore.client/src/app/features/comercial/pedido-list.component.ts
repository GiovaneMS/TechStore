

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import { startWith, switchMap } from 'rxjs/operators';
import { PedidoService, PedidoDto, PedidoStatus } from '../../core/services/pedido.service';

@Component({
  selector: 'app-pedido-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './pedido-list.component.html',
  styleUrls: ['./pedido-list.component.css']
})
export class PedidoListComponent implements OnInit {
  pedidos$!: Observable<PedidoDto[]>;
  statusControl = new FormControl(null);

  PedidoStatus = PedidoStatus;
  statusOptions = Object.keys(PedidoStatus).filter(k => !isNaN(Number(k))).map(k => ({ key: Number(k), value: PedidoStatus[k as any] }));

  constructor(private pedidoService: PedidoService) { }

  ngOnInit(): void {
    this.pedidos$ = this.statusControl.valueChanges.pipe(
      startWith(null),
      switchMap(status => this.pedidoService.getAll(status ?? undefined))
    );
  }
}

