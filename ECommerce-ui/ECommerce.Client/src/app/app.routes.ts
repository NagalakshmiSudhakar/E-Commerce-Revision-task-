
import { Routes } from '@angular/router';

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
}
];
