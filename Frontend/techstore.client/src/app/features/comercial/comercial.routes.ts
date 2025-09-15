
import { Routes } from '@angular/router';
import { PedidoListComponent } from './pedido-list.component';
import { PedidoFormComponent } from './pedido-form.component';
import { PedidoDetailsComponent } from './pedido-details.component';

export const COMERCIAL_ROUTES: Routes = [
    {
        path: '',
        component: PedidoListComponent
    },
    {
        path: 'novo',
        component: PedidoFormComponent
    },
    {
        path: ':id',
        component: PedidoDetailsComponent
    }
];
