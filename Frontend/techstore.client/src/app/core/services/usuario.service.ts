
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface UserDto {
    id: number;
    nome: string;
    email: string;
    cpf: string;
    dataNascimento: Date;
    dataCadastro: Date;
    ultimoLogin?: Date;
}

export interface UserCreateDto {
    nome: string;
    email: string;
    cpf: string;
    dataNascimento: Date;
    password: string;
}

export interface UserUpdateDto {
    nome: string;
    email: string;
    cpf: string;
    dataNascimento: Date;
}

@Injectable({
  providedIn: 'root'
})
export class UsuarioService {
  private apiUrl = `${environment.apiUrl}/users`;

  constructor(private http: HttpClient) { }

  getAll(nomeOuEmail?: string): Observable<UserDto[]> {
    let params = new HttpParams();
    if (nomeOuEmail) {
      params = params.append('nomeOuEmail', nomeOuEmail);
    }
    return this.http.get<UserDto[]>(this.apiUrl, { params });
  }

  getById(id: number): Observable<UserDto> {
    return this.http.get<UserDto>(`${this.apiUrl}/${id}`);
  }

  create(user: UserCreateDto): Observable<UserDto> {
    return this.http.post<UserDto>(this.apiUrl, user);
  }

  update(id: number, user: UserUpdateDto): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, user);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
