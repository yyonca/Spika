import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { AuthResponse, AuthService } from '../../core/services/auth.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { SCHOOL_TYPES } from '../../core/models/school.models';

type RegisterRole = 'Donor' | 'SchoolManager' | 'Mentor';

const DONOR_ROLE = 1; // Backend UserRole.Donor

const SCHOOL_FIELDS = ['schoolName', 'schoolType', 'studentCount', 'province', 'district', 'latitude', 'longitude'] as const;
const MENTOR_FIELDS = ['expertise', 'gradeLevels'] as const;

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  private authService = inject(AuthService);
  private router = inject(Router);

  readonly schoolTypes = SCHOOL_TYPES;
  selectedRole = signal<RegisterRole>('Donor');
  errors = signal<string[]>([]);
  saving = signal(false);

  // Tek form: hesap alanları tüm rollerde ortaktır (sekme değişince kaybolmaz),
  // role özgü alanlar yalnızca o rol seçiliyken etkin olur ve doğrulamaya katılır.
  form = inject(FormBuilder).nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    schoolName: ['', [Validators.required, Validators.maxLength(200)]],
    schoolType: [1, Validators.required],
    studentCount: [40, [Validators.required, Validators.min(1)]],
    province: ['', [Validators.required, Validators.maxLength(50)]],
    district: ['', [Validators.required, Validators.maxLength(50)]],
    latitude: [39.0, [Validators.required, Validators.min(-90), Validators.max(90)]],
    longitude: [35.0, [Validators.required, Validators.min(-180), Validators.max(180)]],
    expertise: ['', [Validators.required, Validators.maxLength(200)]],
    gradeLevels: ['', [Validators.required, Validators.maxLength(100)]]
  });

  constructor() {
    this.setRole('Donor');
  }

  setRole(role: RegisterRole) {
    this.selectedRole.set(role);
    this.errors.set([]);
    SCHOOL_FIELDS.forEach(name => this.toggle(name, role === 'SchoolManager'));
    MENTOR_FIELDS.forEach(name => this.toggle(name, role === 'Mentor'));
  }

  onSubmit() {
    if (this.form.invalid) return;
    this.errors.set([]);
    this.saving.set(true);

    const v = this.form.getRawValue();
    const account = { fullName: v.fullName, email: v.email, password: v.password };

    let request$: Observable<AuthResponse>;
    let target: string;
    switch (this.selectedRole()) {
      case 'SchoolManager':
        request$ = this.authService.registerSchoolManager({
          ...account,
          schoolName: v.schoolName,
          schoolType: v.schoolType,
          studentCount: v.studentCount,
          province: v.province,
          district: v.district,
          latitude: v.latitude,
          longitude: v.longitude
        });
        target = '/okul/panel';
        break;
      case 'Mentor':
        request$ = this.authService.registerMentor({ ...account, expertise: v.expertise, gradeLevels: v.gradeLevels });
        target = '/mentor';
        break;
      default:
        request$ = this.authService.register({ ...account, role: DONOR_ROLE });
        target = '/bagisci/okullar';
    }

    request$.subscribe({
      next: () => this.router.navigate([target]),
      error: (err: unknown) => {
        this.saving.set(false);
        this.errors.set(getErrorMessages(err, 'Kayıt başarısız.'));
      }
    });
  }

  private toggle(name: (typeof SCHOOL_FIELDS)[number] | (typeof MENTOR_FIELDS)[number], enabled: boolean) {
    const control = this.form.controls[name];
    if (enabled) control.enable();
    else control.disable();
  }
}
