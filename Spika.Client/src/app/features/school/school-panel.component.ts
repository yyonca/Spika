import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { SchoolService } from '../../core/services/school.service';
import { NeedService } from '../../core/services/need.service';
import { getErrorMessages } from '../../core/utils/http-error';
import {
  NEED_CATEGORIES,
  NEED_STATUS_LABELS,
  Need,
  SchoolDetail,
  needCategoryLabel,
  schoolTypeLabel
} from '../../core/models/school.models';
import { MebProfileComponent } from '../../shared/meb-profile/meb-profile.component';

@Component({
  selector: 'app-school-panel',
  imports: [DecimalPipe, ReactiveFormsModule, MebProfileComponent],
  templateUrl: './school-panel.component.html',
  styleUrls: ['./school-panel.component.css']
})
export class SchoolPanelComponent implements OnInit {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private schoolService = inject(SchoolService);
  private needService = inject(NeedService);

  readonly categories = NEED_CATEGORIES;
  readonly statusLabels = NEED_STATUS_LABELS;
  readonly categoryLabel = needCategoryLabel;
  readonly typeLabel = schoolTypeLabel;

  school = signal<SchoolDetail | null>(null);
  loading = signal(true);
  loadError = signal<string | null>(null);
  saving = signal(false);
  formErrors = signal<string[]>([]);
  successMessage = signal<string | null>(null);
  editingNeed = signal<Need | null>(null);

  openNeedsCount = computed(() => this.school()?.needs.filter(n => n.status !== 'Fulfilled').length ?? 0);

  needForm = this.fb.nonNullable.group({
    category: [0, Validators.required],
    itemName: ['', [Validators.required, Validators.maxLength(150)]],
    quantity: [1, [Validators.required, Validators.min(1)]],
    ageGroup: ['Tüm sınıflar', [Validators.required, Validators.maxLength(50)]],
    onlyNewOrLightlyUsed: [true],
    noSmallParts: [false],
    cleanAndComplete: [true]
  });

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading.set(true);
    this.loadError.set(null);
    this.schoolService.getMySchool().subscribe({
      next: school => {
        this.school.set(school);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        // Okulu olmayan yetkili okul kayıt ekranına yönlenir
        if (err instanceof HttpErrorResponse && err.status === 404) {
          this.router.navigate(['/okul/kayit']);
          return;
        }
        this.loadError.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }

  startEdit(need: Need) {
    this.editingNeed.set(need);
    this.formErrors.set([]);
    this.successMessage.set(null);
    this.needForm.reset({
      category: this.categories.find(c => c.key === need.category)?.value ?? 0,
      itemName: need.itemName,
      quantity: need.quantity,
      ageGroup: need.ageGroup,
      onlyNewOrLightlyUsed: need.onlyNewOrLightlyUsed,
      noSmallParts: need.noSmallParts,
      cleanAndComplete: need.cleanAndComplete
    });
    // Backend ihtiyacın kategorisini ve adını güncellemiyor; yalnızca miktar, yaş grubu ve koşullar değişir
    this.needForm.controls.category.disable();
    this.needForm.controls.itemName.disable();
  }

  cancelEdit() {
    this.editingNeed.set(null);
    this.resetForm();
  }

  submit() {
    const school = this.school();
    if (this.needForm.invalid || !school) return;

    this.saving.set(true);
    this.formErrors.set([]);
    this.successMessage.set(null);

    const value = this.needForm.getRawValue();
    const editing = this.editingNeed();
    const request$: Observable<unknown> = editing
      ? this.needService.update(school.id, editing.id, {
          quantity: value.quantity,
          ageGroup: value.ageGroup,
          onlyNewOrLightlyUsed: value.onlyNewOrLightlyUsed,
          noSmallParts: value.noSmallParts,
          cleanAndComplete: value.cleanAndComplete
        })
      : this.needService.create(school.id, value);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.successMessage.set(editing ? 'İhtiyaç güncellendi.' : 'İhtiyaç eklendi.');
        this.editingNeed.set(null);
        this.resetForm();
        this.load();
      },
      error: (err: unknown) => {
        this.saving.set(false);
        this.formErrors.set(getErrorMessages(err));
      }
    });
  }

  private resetForm() {
    this.needForm.controls.category.enable();
    this.needForm.controls.itemName.enable();
    this.needForm.reset();
  }
}
