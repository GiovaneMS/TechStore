
import { Routes } from '@angular/router';
import { PessoaListComponent } from './pessoa-list.component';
import { PessoaFormComponent } from './pessoa-form.component';

export const PESSOAS_ROUTES: Routes = [
    {
        path: '',
        component: PessoaListComponent
    },
    {
        path: 'novo',
        component: PessoaFormComponent
    },
    {
        path: 'editar/:id',
        component: PessoaFormComponent
    }
];
