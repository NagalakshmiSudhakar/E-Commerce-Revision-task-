
import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [RouterLink, FormsModule, CommonModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class LoginComponent {
  email = '';
  password = '';
  errorMessage = '';

  constructor(
    private authService: Auth,
    private router: Router
  ) {}

  login(): void {
    this.errorMessage = '';
    this.authService.login({
      email: this.email.trim(),
      password: this.password
    }).subscribe({
      next: response => {
        const destination = response.role === 'Admin'
          ? '/admin/dashboard'
          : '/customer/dashboard';
        void this.router.navigate([destination]);
      },
      error: error => {
        this.errorMessage = error.error?.message || 'Invalid email or password';
      }
    });
  }
}
