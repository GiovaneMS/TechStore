
import { Routes } from '@angular/router';
import { ProdutoListComponent } from './produto-list.component';
import { ProdutoFormComponent } from './produto-form.component';

export const PRODUTOS_ROUTES: Routes = [
    {
        path: '',
        component: ProdutoListComponent
    },
    {
        path: 'novo',
        component: ProdutoFormComponent
    },
    {
        path: 'editar/:id',
        component: ProdutoFormComponent
    }
];
