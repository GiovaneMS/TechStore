
import { Routes } from '@angular/router';
import { UsuarioListComponent } from './usuario-list.component';
import { UsuarioFormComponent } from './usuario-form.component';

export const USUARIOS_ROUTES: Routes = [
    {
        path: '',
        component: UsuarioListComponent
    },
    {
        path: 'novo',
        component: UsuarioFormComponent
    },
    {
        path: 'editar/:id',
        component: UsuarioFormComponent
    }
];
