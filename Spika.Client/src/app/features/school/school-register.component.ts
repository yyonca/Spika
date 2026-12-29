import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { SchoolService } from '../../core/services/school.service';
import { getErrorMessages } from '../../core/utils/http-error';

// Okulu olmayan okul yetkilisi buraya yönlenir; okul MEB kurum koduyla doğrulanır ve listedeyse otomatik onaylanır
@Component({
  selector: 'app-school-register',
  imports: [ReactiveFormsModule],
  templateUrl: './school-register.component.html'
})
export class SchoolRegisterComponent {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private schoolService = inject(SchoolService);

  saving = signal(false);
  errors = signal<string[]>([]);

  form = this.fb.nonNullable.group({
    studentCount: [40, [Validators.required, Validators.min(1)]],
    address: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(500)]]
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
