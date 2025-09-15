import { Routes } from '@angular/router';
import { LayoutComponent } from './core/layout/layout.component';
import { LoginComponent } from './features/auth/login.component';
import { RegisterComponent } from './features/auth/register.component';
import { authGuard } from './core/guards/auth.guard';
import { HomeComponent } from './features/home/home.component';

export const routes: Routes = [
    {
        path: 'login',
        component: LoginComponent
    },
    {
        path: 'registrar',
        component: RegisterComponent
    },
    {
        path: '',
        component: LayoutComponent,
        canActivate: [authGuard],
        children: [
            {
                path: '',
                redirectTo: 'home',
                pathMatch: 'full'
            },
            {
                path: 'home',
                component: HomeComponent
            },
            {
                path: 'pessoas',
                loadChildren: () => import('./features/pessoas/pessoas.routes').then(m => m.PESSOAS_ROUTES)
            },
            {
                path: 'produtos',
                loadChildren: () => import('./features/produtos/produtos.routes').then(m => m.PRODUTOS_ROUTES)
            },
            {
                path: 'comercial',
                loadChildren: () => import('./features/comercial/comercial.routes').then(m => m.COMERCIAL_ROUTES)
            },
            {
                path: 'usuarios',
                loadChildren: () => import('./features/usuarios/usuarios.routes').then(m => m.USUARIOS_ROUTES)
            },
            {
                path: 'perfil',
                loadChildren: () => import('./features/perfil/perfil.routes').then(m => m.PERFIL_ROUTES)
            }
        ]
    },
    {
        path: '**',
        redirectTo: ''
    }
];
