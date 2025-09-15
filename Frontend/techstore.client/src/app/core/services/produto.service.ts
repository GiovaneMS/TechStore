
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ProdutoDto {
  id: number;
  descricao: string;
  descricaoTecnica: string;
  valor: number;
  dataCadastro: Date;
  dataEdicao?: Date;
}

export interface ProdutoCreateUpdateDto {
  descricao: string;
  descricaoTecnica: string;
  valor: number;
}

@Injectable({
  providedIn: 'root'
})
export class ProdutoService {
  private apiUrl = `${environment.apiUrl}/produtos`;

  constructor(private http: HttpClient) { }

  getAll(descricao?: string): Observable<ProdutoDto[]> {
    let params = new HttpParams();
    if (descricao) {
      params = params.append('descricao', descricao);
    }
    return this.http.get<ProdutoDto[]>(this.apiUrl, { params });
  }

  getById(id: number): Observable<ProdutoDto> {
    return this.http.get<ProdutoDto>(`${this.apiUrl}/${id}`);
  }

  create(produto: ProdutoCreateUpdateDto): Observable<ProdutoDto> {
    return this.http.post<ProdutoDto>(this.apiUrl, produto);
  }

  update(id: number, produto: ProdutoCreateUpdateDto): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, produto);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
