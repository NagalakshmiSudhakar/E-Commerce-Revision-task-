
import { Component, ChangeDetectorRef } from '@angular/core';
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

  constructor(
    private authService: Auth,
    private cdr: ChangeDetectorRef
  ) {}

  register() {
    this.errorMessage = '';
    this.successMessage = '';

    this.authService.register({
      name: this.name,
      email: this.email,
      password: this.password
    }).subscribe({
      next: (response) => {
        console.log('Registration response:', response);

        this.successMessage =
          'Registration successful! You can now log in.';

        this.name = '';
        this.email = '';
        this.password = '';

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Registration error:', error);

        this.errorMessage =
          error.error?.message || 'Registration failed';

        this.cdr.detectChanges();
      }
    });
  }
}
