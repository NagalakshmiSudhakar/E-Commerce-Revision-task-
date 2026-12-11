
import { Routes } from '@angular/router';
import { authGuard } from './guards/auth-guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },
  {
    path: 'home',
    loadComponent: () =>
      import('./components/home/home').then(m => m.HomeComponent)
  },
  {
    path: 'categories',
    loadComponent: () =>
      import('./components/category/category').then(m => m.CategoryComponent)
  },
  {
    path: 'products',
    loadComponent: () =>
      import('./components/product/product').then(m => m.ProductComponent)
  },
  {
    path: 'login',
    loadComponent: () =>
      import('./components/login/login').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./components/register/register').then(m => m.Register)
  },
  {
    path: 'admin/dashboard',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./components/admin-dashboard/admin-dashboard')
        .then(m => m.AdminDashboardComponent)
  },
  {
    path: '**',
    redirectTo: 'home'
  }
];
