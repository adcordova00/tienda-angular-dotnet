import { Routes } from '@angular/router';
import { CrudComponent } from './pages/crud/crud.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'categorias' },
  { path: ':entity', component: CrudComponent },
  { path: '**', redirectTo: 'categorias' },
];
