
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Auth } from '../../services/auth';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [RouterLink, FormsModule, CommonModule],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
  name = '';
  email = '';
  password = '';
  errorMessage = '';
  successMessage = '';

  constructor(private authService: Auth) {}

  register(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.authService.register({
      name: this.name.trim(),
      email: this.email.trim(),
      password: this.password
    }).subscribe({
      next: () => {
        this.successMessage = 'Registration successful! You can now log in.';
        this.name = '';
        this.email = '';
        this.password = '';
      },
      error: error => {
        this.errorMessage = error.error?.message || 'Registration failed';
      }
    });
  }
}
