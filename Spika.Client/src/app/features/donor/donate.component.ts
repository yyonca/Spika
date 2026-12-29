import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SchoolService } from '../../core/services/school.service';
import { DonationService } from '../../core/services/donation.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { Need, SchoolDetail, needCategoryLabel, remainingQuantity, schoolTypeLabel } from '../../core/models/school.models';
import { CreateDonationResult, ITEM_CONDITIONS } from '../../core/models/donation.models';
import { MebProfileComponent } from '../../shared/meb-profile/meb-profile.component';

interface Selection {
  quantity: number;
  condition: number;
}

// Bağışçı bir okulun henüz karşılanmamış ihtiyaçlarından seçip bağış oluşturur
@Component({
  selector: 'app-donate',
  imports: [RouterLink, MebProfileComponent],
  templateUrl: './donate.component.html',
  styleUrl: './donate.component.css'
})
export class DonateComponent implements OnInit {
  private schoolService = inject(SchoolService);
  private donationService = inject(DonationService);

  // Rota parametresi (withComponentInputBinding)
  id = input.required<string>();

  readonly conditions = ITEM_CONDITIONS;
  readonly categoryLabel = needCategoryLabel;
  readonly typeLabel = schoolTypeLabel;
  readonly remaining = remainingQuantity;

  school = signal<SchoolDetail | null>(null);
  loading = signal(true);
  loadError = signal<string | null>(null);

  selections = signal<Record<string, Selection>>({});
  isAnonymous = signal(false);

  submitting = signal(false);
  submitErrors = signal<string[]>([]);
  result = signal<CreateDonationResult | null>(null);
  copied = signal(false);

  // Yalnızca bağışlanabilir miktarı kalan ihtiyaçlar listelenir
  openNeeds = computed(() => (this.school()?.needs ?? []).filter(n => remainingQuantity(n) > 0));

  selectedItems = computed(() =>
    this.openNeeds()
      .map(need => ({ need, ...this.selectionFor(need) }))
      .filter(item => item.quantity > 0)
  );

  totalQuantity = computed(() => this.selectedItems().reduce((sum, item) => sum + item.quantity, 0));

  ngOnInit() {
    this.schoolService.getSchool(this.id()).subscribe({
      next: school => {
        this.school.set(school);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.loadError.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }

  selectionFor(need: Need): Selection {
    return this.selections()[need.id] ?? { quantity: 0, condition: 0 };
  }

  // Kabul koşulu: okul yalnızca yeni veya az kullanılmış istiyorsa "Kullanılmış" seçilemez
  isConditionAllowed(need: Need, condition: number) {
    return !(need.onlyNewOrLightlyUsed && condition === 2);
  }

  setQuantity(need: Need, value: number) {
    const quantity = Math.min(Math.max(Math.round(value) || 0, 0), remainingQuantity(need));
    this.update(need, { quantity });
  }

  step(need: Need, delta: number) {
    this.setQuantity(need, this.selectionFor(need).quantity + delta);
  }

  setCondition(need: Need, condition: number) {
    if (this.isConditionAllowed(need, condition)) this.update(need, { condition });
  }

  onQuantityInput(need: Need, event: Event) {
    const input = event.target as HTMLInputElement;
    this.setQuantity(need, input.valueAsNumber);
    // Sınırlanan değer öncekiyle aynıysa Angular kutuyu yeniden yazmaz; ekranda geçersiz sayı kalmasın
    input.value = String(this.selectionFor(need).quantity);
  }

  onConditionChange(need: Need, event: Event) {
    this.setCondition(need, Number((event.target as HTMLSelectElement).value));
  }

  onAnonymousChange(event: Event) {
    this.isAnonymous.set((event.target as HTMLInputElement).checked);
  }

  conditionLabel(value: number) {
    return this.conditions.find(c => c.value === value)?.label ?? '';
  }

  copyAddress(text: string) {
    navigator.clipboard?.writeText(text).then(() => {
      this.copied.set(true);
      setTimeout(() => this.copied.set(false), 2000);
    });
  }

  submit() {
    const school = this.school();
    if (!school || !this.selectedItems().length) return;

    this.submitting.set(true);
    this.submitErrors.set([]);
    this.donationService.create({
      schoolId: school.id,
      isAnonymous: this.isAnonymous(),
      items: this.selectedItems().map(item => ({
        needId: item.need.id,
        quantity: item.quantity,
        itemCondition: item.condition
      }))
    }).subscribe({
      next: res => {
        this.submitting.set(false);
        this.result.set(res);
      },
      error: (err: unknown) => {
        this.submitting.set(false);
        this.submitErrors.set(getErrorMessages(err, 'Bağış oluşturulamadı.'));
      }
    });
  }

  private update(need: Need, change: Partial<Selection>) {
    this.selections.update(all => ({ ...all, [need.id]: { ...this.selectionFor(need), ...change } }));
  }
}
