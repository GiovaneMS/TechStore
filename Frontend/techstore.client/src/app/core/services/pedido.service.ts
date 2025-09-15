
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export enum PedidoStatus {
    Criado = 0,
    Pago = 1,
    Cancelado = 2
}

export interface PedidoItemDto {
    id: number;
    produtoId: number;
    produtoDescricao: string;
    quantidade: number;
    valorUnitario: number;
    desconto: number;
    valorTotalItem: number;
}

export interface PedidoDto {
    id: number;
    clienteId: number;
    clienteNome: string;
    dataCadastro: Date;
    dataPagamento?: Date;
    dataCancelamento?: Date;
    status: string;
    valorTotal: number;
    itens: PedidoItemDto[];
}

export interface PedidoItemCreateDto {
    produtoId: number;
    quantidade: number;
    desconto?: number;
}

export interface PedidoCreateDto {
    clienteId: number;
    itens: PedidoItemCreateDto[];
}

export interface PedidoUpdateDto {
    clienteId: number;
}

export interface PedidoItemUpdateDto {
    quantidade: number;
    desconto: number;
}


@Injectable({
  providedIn: 'root'
})
export class PedidoService {
  private apiUrl = `${environment.apiUrl}/pedidos`;

  constructor(private http: HttpClient) { }


  getAll(status?: PedidoStatus): Observable<PedidoDto[]> {
    let params = new HttpParams();
    if (status !== undefined && status !== null) {
      params = params.append('status', status.toString());
    }
    return this.http.get<PedidoDto[]>(this.apiUrl, { params });
  }

  getById(id: number): Observable<PedidoDto> {
    return this.http.get<PedidoDto>(`${this.apiUrl}/${id}`);
  }

  create(pedido: PedidoCreateDto): Observable<PedidoDto> {
    return this.http.post<PedidoDto>(this.apiUrl, pedido);
  }

  update(id: number, pedido: PedidoUpdateDto): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, pedido);
  }

  pagar(id: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${id}/pagar`, {});
  }

  cancelar(id: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${id}/cancelar`, {});
  }


  getItens(pedidoId: number): Observable<PedidoItemDto[]> {
      return this.http.get<PedidoItemDto[]>(`${this.apiUrl}/${pedidoId}/itens`);
  }

  addItem(pedidoId: number, item: PedidoItemCreateDto): Observable<PedidoItemDto> {
    return this.http.post<PedidoItemDto>(`${this.apiUrl}/${pedidoId}/itens`, item);
  }

  updateItem(pedidoId: number, itemId: number, item: PedidoItemUpdateDto): Observable<any> {
    return this.http.put(`${this.apiUrl}/${pedidoId}/itens/${itemId}`, item);
  }

  removeItem(pedidoId: number, itemId: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${pedidoId}/itens/${itemId}`);
  }
}
