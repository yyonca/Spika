import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthResponse, AuthService, DevUser } from '../../core/services/auth.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { LogoComponent } from '../../shared/logo/logo.component';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink, LogoComponent],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  private authService = inject(AuthService);
  private router = inject(Router);

  loginForm = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });
  devUsers = signal<DevUser[]>([]);
  errors = signal<string[]>([]);

  readonly roleLabels: Record<string, string> = {
    Admin: 'Yönetici',
    SchoolManager: 'Okul yetkilisi',
    Mentor: 'Mentor',
    Donor: 'Bağışçı'
  };

  ngOnInit() {
    // Hızlı giriş listesi; API Development ortamında değilse liste boş kalır
    this.authService.getDevUsers().subscribe({
      next: users => this.devUsers.set(users),
      error: () => this.devUsers.set([])
    });
  }

  onLogin() {
    if (this.loginForm.invalid) return;
    this.errors.set([]);
    this.authService.login(this.loginForm.getRawValue()).subscribe({
      next: res => this.redirectByRole(res),
      error: err => this.errors.set(getErrorMessages(err, 'Giriş başarısız.'))
    });
  }

  quickLogin(user: DevUser) {
    this.authService.devLogin(user.id).subscribe({
      next: res => this.redirectByRole(res),
      error: err => this.errors.set(getErrorMessages(err, 'Hızlı giriş başarısız.'))
    });
  }

  fillForm(user: DevUser) {
    this.errors.set([]);
    this.loginForm.setValue({ email: user.email, password: user.password });
  }

  private redirectByRole(res: AuthResponse) {
    if (res.role === 'Admin') this.router.navigate(['/admin/genel']);
    else if (res.role === 'SchoolManager') this.router.navigate(['/okul/panel']);
    else if (res.role === 'Mentor') this.router.navigate(['/mentor']);
    else this.router.navigate(['/bagisci/okullar']);
  }
}
