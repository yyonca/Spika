import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { SchoolService } from '../../core/services/school.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { SCHOOL_TYPES } from '../../core/models/school.models';

// Okulu olmayan okul yetkilisi buraya yönlenir; kaydedilen okul admin onayına kadar bağışçılara görünmez
@Component({
  selector: 'app-school-register',
  imports: [ReactiveFormsModule],
  templateUrl: './school-register.component.html'
})
export class SchoolRegisterComponent {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private schoolService = inject(SchoolService);

  readonly schoolTypes = SCHOOL_TYPES;
  saving = signal(false);
  errors = signal<string[]>([]);

  form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    type: [1, Validators.required],
    studentCount: [40, [Validators.required, Validators.min(1)]],
    province: ['', [Validators.required, Validators.maxLength(50)]],
    district: ['', [Validators.required, Validators.maxLength(50)]],
    latitude: [39.0, [Validators.required, Validators.min(-90), Validators.max(90)]],
    longitude: [35.0, [Validators.required, Validators.min(-180), Validators.max(180)]]
  });

  submit() {
    if (this.form.invalid) return;
    this.saving.set(true);
    this.errors.set([]);
    this.schoolService.createSchool(this.form.getRawValue()).subscribe({
      next: () => this.router.navigate(['/okul/panel']),
      error: (err: unknown) => {
        this.saving.set(false);
        this.errors.set(getErrorMessages(err));
      }
    });
  }
}
