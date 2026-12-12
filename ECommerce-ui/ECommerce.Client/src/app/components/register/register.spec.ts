import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { Auth, AuthResponse } from '../../services/auth';
import { Register } from './register';

const registeredCustomer: AuthResponse = {
  userId: 11,
  name: 'New Customer',
  email: 'customer@example.com',
  role: 'Customer',
  token: 'signed-token',
};

describe('Register', () => {
  let component: Register;
  let fixture: ComponentFixture<Register>;
  let auth: { register: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    auth = { register: vi.fn(() => of(registeredCustomer)) };
    await TestBed.configureTestingModule({
      imports: [Register],
      providers: [provideRouter([]), { provide: Auth, useValue: auth }],
    }).compileComponents();

    fixture = TestBed.createComponent(Register);
    component = fixture.componentInstance;
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  });

  it('disables registration until required fields are valid', () => {
    const button: HTMLButtonElement = fixture.nativeElement.querySelector('button');
    expect(button.disabled).toBe(true);
  });

  it('submits a valid customer form and shows confirmation', () => {
    const formFields: [string, string][] = [
      ['name', 'New Customer'],
      ['email', 'customer@example.com'],
      ['password', 'Customer@123'],
    ];

    for (const [name, value] of formFields) {
      const input: HTMLInputElement = fixture.nativeElement.querySelector(`[name="${name}"]`);
      input.value = value;
      input.dispatchEvent(new Event('input'));
    }
    fixture.detectChanges();

    const button: HTMLButtonElement = fixture.nativeElement.querySelector('button');
    expect(button.disabled).toBe(false);
    button.click();
    fixture.detectChanges();

    expect(auth.register).toHaveBeenCalledWith({
      name: 'New Customer',
      email: 'customer@example.com',
      password: 'Customer@123',
    });
    expect(component.successMessage).toContain('Registration successful');
  });

  it('shows duplicate-email errors from the API', () => {
    auth.register.mockReturnValue(throwError(() => ({ error: { message: 'Email is already registered.' } })));
    component.register();

    expect(component.errorMessage).toBe('Email is already registered.');
  });
});
