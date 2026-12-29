import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { DonationService } from '../../core/services/donation.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { IncomingDonation, cargoLabel, finalReason, itemConditionLabel, statusLabel } from '../../core/models/donation.models';

// Okul gelen bağışları görür. Paket kodu listede gösterilmez: yetkili kodu kutunun üzerinden okuyup girer,
// böylece paketin gerçekten okula ulaştığı kanıtlanır.
@Component({
  selector: 'app-school-donations',
  imports: [DatePipe, FormsModule],
  templateUrl: './school-donations.component.html',
  styleUrl: './school-donations.component.css'
})
export class SchoolDonationsComponent implements OnInit {
  private donationService = inject(DonationService);
  private router = inject(Router);

  readonly statusLabel = statusLabel;
  readonly cargoLabel = cargoLabel;
  readonly conditionLabel = itemConditionLabel;
  readonly finalReason = finalReason;

  donations = signal<IncomingDonation[]>([]);
  loading = signal(true);
  loadError = signal<string | null>(null);

  codes: Record<string, string> = {};
  reasons: Record<string, string> = {};
  rejecting = signal<string | null>(null);
  busyId = signal<string | null>(null);
  rowError = signal<{ id: string; messages: string[] } | null>(null);
  message = signal<string | null>(null);

  waiting = computed(() => this.donations().filter(d => d.canRespond));
  done = computed(() => this.donations().filter(d => !d.canRespond));

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading.set(true);
    this.loadError.set(null);
    this.donationService.getIncoming().subscribe({
      next: donations => {
        this.donations.set(donations);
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

  codeFor(d: IncomingDonation): string {
    return (this.codes[d.id] ?? '').trim();
  }

  receive(d: IncomingDonation) {
    this.run(d, this.donationService.receive(d.id, this.codeFor(d)), 'Bağış teslim alındı. İhtiyaç listeniz güncellendi.');
  }

  startReject(d: IncomingDonation) {
    this.rejecting.set(d.id);
    this.rowError.set(null);
  }

  reject(d: IncomingDonation) {
    const reason = (this.reasons[d.id] ?? '').trim();
    this.run(d, this.donationService.reject(d.id, this.codeFor(d), reason), 'Bağış reddedildi. Ayrılan miktar ihtiyaç listenize geri döndü.');
  }

  errorsFor(d: IncomingDonation): string[] {
    const e = this.rowError();
    return e && e.id === d.id ? e.messages : [];
  }

  private run(d: IncomingDonation, request$: Observable<void>, success: string) {
    this.busyId.set(d.id);
    this.rowError.set(null);
    this.message.set(null);
    request$.subscribe({
      next: () => {
        this.busyId.set(null);
        this.rejecting.set(null);
        delete this.codes[d.id];
        delete this.reasons[d.id];
        this.message.set(success);
        this.load();
      },
      error: (err: unknown) => {
        this.busyId.set(null);
        this.rowError.set({ id: d.id, messages: getErrorMessages(err) });
      }
    });
  }
}
