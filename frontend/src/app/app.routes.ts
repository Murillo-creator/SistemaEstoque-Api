import { Routes } from '@angular/router';
import { authGuard } from './guardas/auth-guard';
import { Categorias } from './paginas/categorias/categorias';
import { Login } from './paginas/login/login';
import { Produtos } from './paginas/produtos/produtos';
import { Relatorio } from './paginas/relatorio/relatorio';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'produtos', component: Produtos, canActivate: [authGuard] },
  { path: 'categorias', component: Categorias, canActivate: [authGuard] },
  { path: 'relatorio', component: Relatorio, canActivate: [authGuard] },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' },
];
