import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-customer-dashboard',
  standalone: true,
  template: `
    <main class="customer-dashboard">
      <h1>Customer Portal</h1>
      <p>Welcome to your account. Browse products and categories to find your next purchase.</p>
      <a routerLink="/products">Browse products</a>
    </main>
  `,
  imports: [RouterLink],
})
export class CustomerDashboardComponent {}
