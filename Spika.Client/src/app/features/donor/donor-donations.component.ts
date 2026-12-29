import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe, NgTemplateOutlet } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { DonationService } from '../../core/services/donation.service';
import { getErrorMessages } from '../../core/utils/http-error';
import {
  CARGO_COMPANIES,
  DONATION_FLOW,
  MyDonation,
  cargoLabel,
  finalReason,
  itemConditionLabel,
  statusLabel
} from '../../core/models/donation.models';

interface TrackingDraft {
  company: number;
  number: string;
}

// Bağışçı bağışlarını izler: kargoya verdikten sonra takip numarasını girer, kargoya vermediği bağışı iptal eder
@Component({
  selector: 'app-donor-donations',
  imports: [DatePipe, FormsModule, NgTemplateOutlet, RouterLink],
  templateUrl: './donor-donations.component.html',
  styleUrl: './donor-donations.component.css'
})
export class DonorDonationsComponent implements OnInit {
  private donationService = inject(DonationService);

  readonly cargoCompanies = CARGO_COMPANIES;
  readonly flow = DONATION_FLOW;
  readonly statusLabel = statusLabel;
  readonly cargoLabel = cargoLabel;
  readonly conditionLabel = itemConditionLabel;
  readonly finalReason = finalReason;

  donations = signal<MyDonation[]>([]);
  loading = signal(true);
  loadError = signal<string | null>(null);

  drafts: Record<string, TrackingDraft> = {};
  editing = signal<string | null>(null);
  busyId = signal<string | null>(null);
  rowError = signal<{ id: string; messages: string[] } | null>(null);
  message = signal<string | null>(null);

  active = computed(() => this.donations().filter(d => d.status === 'AwaitingShipment' || d.status === 'Shipped'));
  closed = computed(() => this.donations().filter(d => d.status !== 'AwaitingShipment' && d.status !== 'Shipped'));

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading.set(true);
    this.loadError.set(null);
    this.donationService.getMine().subscribe({
      next: donations => {
        this.donations.set(donations);
        this.drafts = Object.fromEntries(donations.map(d => [d.id, {
          company: this.cargoCompanies.find(c => c.key === d.cargoCompany)?.value ?? 0,
          number: d.trackingNumber ?? ''
        }]));
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.loadError.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }

  // Akıştaki adımın tamamlanıp tamamlanmadığı (ret ve iptalde akış durur)
  stepState(d: MyDonation, step: string): 'done' | 'current' | 'todo' {
    const current = this.flow.indexOf(d.status);
    const index = this.flow.indexOf(step as MyDonation['status']);
    if (current < 0) return index === 0 ? 'done' : 'todo';
    if (index < current) return 'done';
    return index === current ? (d.status === 'Delivered' ? 'done' : 'current') : 'todo';
  }

  showTrackingForm(d: MyDonation): boolean {
    return d.canEditTracking && (!d.trackingNumber || this.editing() === d.id);
  }

  saveTracking(d: MyDonation) {
    const draft = this.drafts[d.id];
    this.busyId.set(d.id);
    this.rowError.set(null);
    this.message.set(null);
    this.donationService.setTracking(d.id, draft.company, draft.number.trim()).subscribe({
      next: () => {
        this.busyId.set(null);
        this.editing.set(null);
        this.message.set(d.trackingNumber ? 'Kargo bilgisi güncellendi.' : 'Takip numarası kaydedildi. Bağışın "Kargoya verildi" durumuna geçti.');
        this.load();
      },
      error: (err: unknown) => {
        this.busyId.set(null);
        this.rowError.set({ id: d.id, messages: getErrorMessages(err) });
      }
    });
  }

  cancel(d: MyDonation) {
    if (!confirm(`${d.packageCode} kodlu bağış iptal edilsin mi? Ayırdığın miktar okulun ihtiyaç listesine geri döner.`)) return;
    this.busyId.set(d.id);
    this.rowError.set(null);
    this.message.set(null);
    this.donationService.cancel(d.id).subscribe({
      next: () => {
        this.busyId.set(null);
        this.message.set('Bağış iptal edildi.');
        this.load();
      },
      error: (err: unknown) => {
        this.busyId.set(null);
        this.rowError.set({ id: d.id, messages: getErrorMessages(err) });
      }
    });
  }

  errorsFor(d: MyDonation): string[] {
    const e = this.rowError();
    return e && e.id === d.id ? e.messages : [];
  }
}
