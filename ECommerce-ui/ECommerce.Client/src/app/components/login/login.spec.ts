import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { Auth, AuthResponse } from '../../services/auth';
import { LoginComponent } from './login';

const adminResponse: AuthResponse = {
  userId: 7,
  name: 'Site Admin',
  email: 'admin@example.com',
  role: 'Admin',
  token: 'signed-token',
};

describe('LoginComponent', () => {
  let component: LoginComponent;
  let fixture: ComponentFixture<LoginComponent>;
  let auth: { login: ReturnType<typeof vi.fn> };
  let router: Router;

  beforeEach(async () => {
    auth = { login: vi.fn(() => of(adminResponse)) };

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [
        provideRouter([]),
        { provide: Auth, useValue: auth },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  });

  it('disables submission while required fields are empty', () => {
    const button: HTMLButtonElement = fixture.nativeElement.querySelector('button');
    expect(button.disabled).toBe(true);
  });

  it('submits credentials and sends admins to the admin portal', () => {
    component.email = ' admin@example.com ';
    component.password = 'Admin@123';
    component.login();

    expect(auth.login).toHaveBeenCalledWith({ email: 'admin@example.com', password: 'Admin@123' });
    expect(router.navigate).toHaveBeenCalledWith(['/admin/dashboard']);
  });

  it('sends customers to the customer portal', () => {
    auth.login.mockReturnValue(of({ ...adminResponse, role: 'Customer' }));
    component.login();

    expect(router.navigate).toHaveBeenCalledWith(['/customer/dashboard']);
  });

  it('shows a login failure without navigating', () => {
    auth.login.mockReturnValue(throwError(() => ({ error: { message: 'Invalid credentials' } })));
    component.login();

    expect(component.errorMessage).toBe('Invalid credentials');
    expect(router.navigate).not.toHaveBeenCalled();
  });
});
