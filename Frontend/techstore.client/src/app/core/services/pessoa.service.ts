
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ClienteDto {
  id: number;
  nome: string;
  cpf: string;
  email: string;
  telefone: string;
  dataCadastro: Date;
  dataEdicao?: Date;
}

export interface ClienteCreateUpdateDto {
  nome: string;
  cpf: string;
  email: string;
  telefone: string;
}

@Injectable({
  providedIn: 'root'
})
export class PessoaService {
  private apiUrl = `${environment.apiUrl}/clientes`;

  constructor(private http: HttpClient) { }

  getAll(nome?: string): Observable<ClienteDto[]> {
    let params = new HttpParams();
    if (nome) {
      params = params.append('nome', nome);
    }
    return this.http.get<ClienteDto[]>(this.apiUrl, { params });
  }

  getById(id: number): Observable<ClienteDto> {
    return this.http.get<ClienteDto>(`${this.apiUrl}/${id}`);
  }

  create(pessoa: ClienteCreateUpdateDto): Observable<ClienteDto> {
    return this.http.post<ClienteDto>(this.apiUrl, pessoa);
  }

  update(id: number, pessoa: ClienteCreateUpdateDto): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, pessoa);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
