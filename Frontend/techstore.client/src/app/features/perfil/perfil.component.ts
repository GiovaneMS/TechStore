

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { PerfilService, ProfileDto } from '../../core/services/perfil.service';

@Component({
  selector: 'app-perfil',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './perfil.component.html',
  styleUrls: ['./perfil.component.css']
})
export class PerfilComponent implements OnInit {
  profileForm!: FormGroup;
  passwordForm!: FormGroup;
  
  profileMessage: { type: 'success' | 'error', text: string } | null = null;
  passwordMessage: { type: 'success' | 'error', text: string } | null = null;

  constructor(
    private fb: FormBuilder,
    private perfilService: PerfilService
  ) {}

  ngOnInit(): void {
    this.initForms();
    this.loadProfile();
  }

  initForms(): void {
    this.profileForm = this.fb.group({
      nome: ['', Validators.required],
      email: [{ value: '', disabled: true }], 
      cpf: [{ value: '', disabled: true }], 
      dataNascimento: ['', Validators.required]
    });

    this.passwordForm = this.fb.group({
      oldPassword: ['', Validators.required],
      newPassword: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  loadProfile(): void {
    this.perfilService.getProfile().subscribe((profile: any) => {
      this.profileForm.patchValue({
        ...profile,
        dataNascimento: this.formatDate(profile.dataNascimento)  
      });
    });
  }

  onProfileSubmit(): void {
    if (this.profileForm.invalid) return;

    this.profileMessage = null;
    const profileData = this.profileForm.getRawValue(); 

    this.perfilService.updateProfile({ nome: profileData.nome, dataNascimento: profileData.dataNascimento }).subscribe({
      next: () => {
        this.profileMessage = { type: 'success', text: 'Perfil atualizado com sucesso!' };
      },
      error: (err: any) => {
        this.profileMessage = { type: 'error', text: err.error?.message || 'Erro ao atualizar o perfil.' };
      }
    });
  }

  onPasswordSubmit(): void {
    if (this.passwordForm.invalid) return;

    this.passwordMessage = null;
    this.perfilService.changePassword(this.passwordForm.value).subscribe({
      next: () => {
        this.passwordMessage = { type: 'success', text: 'Senha alterada com sucesso!' };
        this.passwordForm.reset();
      },
      error: (err: any) => {
        this.passwordMessage = { type: 'error', text: err.error?.message || 'Erro ao alterar a senha.' };
      }
    });
  }

  private formatDate(date: Date | string): string {
    if (!date) return '';
    const d = new Date(date);
    const year = d.getFullYear();
    const month = ('0' + (d.getMonth() + 1)).slice(-2);
    const day = ('0' + d.getDate()).slice(-2);
    return `${year}-${month}-${day}`;
  }
}

