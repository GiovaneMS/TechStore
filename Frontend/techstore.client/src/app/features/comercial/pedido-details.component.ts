
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Observable, Subject } from 'rxjs';
import { switchMap, startWith } from 'rxjs/operators';
import { PedidoService, PedidoDto } from '../../core/services/pedido.service';

@Component({
  selector: 'app-pedido-details',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './pedido-details.component.html',
  styleUrls: ['./pedido-details.component.css']
})
export class PedidoDetailsComponent implements OnInit {
  pedido$!: Observable<PedidoDto>;
  pedidoId!: number;
  private refresh$ = new Subject<void>();

  constructor(
    private pedidoService: PedidoService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.pedidoId = this.route.snapshot.params['id'];
    this.pedido$ = this.refresh$.pipe(
      startWith(null),
      switchMap(() => this.pedidoService.getById(this.pedidoId))
    );
  }

  pagarPedido(): void {
    if (confirm('Tem certeza que deseja marcar este pedido como PAGO?')) {
      this.pedidoService.pagar(this.pedidoId).subscribe({
        next: () => {
          alert('Pedido pago com sucesso!');
          this.refresh$.next();
        },
        error: (err: any) => alert(err.error?.message || 'Erro ao pagar o pedido.')
      });
    }
  }

  cancelarPedido(): void {
    if (confirm('Tem certeza que deseja CANCELAR este pedido?')) {
      this.pedidoService.cancelar(this.pedidoId).subscribe({
        next: () => {
          alert('Pedido cancelado com sucesso!');
          this.refresh$.next();
        },
        error: (err: any) => alert(err.error?.message || 'Erro ao cancelar o pedido.')
      });
    }
  }

  removerItem(itemId: number): void {
    if (confirm('Tem certeza que deseja remover este item do pedido?')) {
      this.pedidoService.removeItem(this.pedidoId, itemId).subscribe({
        next: () => {
          alert('Item removido com sucesso!');
          this.refresh$.next();
        },
        error: (err: any) => alert(err.error?.message || 'Erro ao remover o item.')
      });
    }
  }
}
