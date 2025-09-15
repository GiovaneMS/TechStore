
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ProfileDto {
    id: number;
    nome: string;
    email: string;
    cpf: string;
    dataNascimento: Date;
}

export interface ProfileUpdateDto {
    nome: string;
    dataNascimento: Date;
}

export interface ChangePasswordDto {
    oldPassword: string;
    newPassword: string;
}

@Injectable({
  providedIn: 'root'
})
export class PerfilService {
  private apiUrl = `${environment.apiUrl}/profile`;

  constructor(private http: HttpClient) { }

  getProfile(): Observable<ProfileDto> {
    return this.http.get<ProfileDto>(this.apiUrl);
  }

  updateProfile(profileData: ProfileUpdateDto): Observable<any> {
    return this.http.put(this.apiUrl, profileData);
  }

  changePassword(passwordData: ChangePasswordDto): Observable<any> {
    return this.http.post(`${this.apiUrl}/change-password`, passwordData);
  }
}
