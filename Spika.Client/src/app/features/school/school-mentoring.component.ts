import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Observable, forkJoin } from 'rxjs';
import { MentoringService } from '../../core/services/mentoring.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { AvailableSlot, SchoolReservation, stars } from '../../core/models/mentoring.models';

@Component({
  selector: 'app-school-mentoring',
  imports: [DatePipe, DecimalPipe, FormsModule],
  templateUrl: './school-mentoring.component.html',
  styleUrls: ['./school-mentoring.component.css']
})
export class SchoolMentoringComponent implements OnInit {
  private mentoring = inject(MentoringService);
  private router = inject(Router);

  readonly stars = stars;
  readonly ratings = [5, 4, 3, 2, 1];

  slots = signal<AvailableSlot[]>([]);
  reservations = signal<SchoolReservation[]>([]);
  loading = signal(true);
  loadError = signal<string | null>(null);

  // Satır bazlı işlem durumu: hangi satırda istek var, hata nerede
  busyId = signal<string | null>(null);
  rowError = signal<{ id: string; message: string } | null>(null);
  message = signal<string | null>(null);

  topics: Record<string, string> = {};

  reviewingId = signal<string | null>(null);
  reviewRating = 5;
  reviewComment = '';

  upcoming = computed(() => this.reservations().filter(r => !r.isCompleted));
  completed = computed(() =>
    this.reservations()
      .filter(r => r.isCompleted)
      .sort((a, b) => b.startTime.localeCompare(a.startTime))
  );

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading.set(true);
    this.loadError.set(null);
    forkJoin({
      slots: this.mentoring.getAvailableSlots(),
      reservations: this.mentoring.getReservations()
    }).subscribe({
      next: ({ slots, reservations }) => {
        this.slots.set(slots);
        this.reservations.set(reservations);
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

  canCancel(r: SchoolReservation): boolean {
    return !r.isCompleted && new Date(r.startTime).getTime() > Date.now();
  }

  errorFor(id: string): string | null {
    const e = this.rowError();
    return e && e.id === id ? e.message : null;
  }

  reserve(slot: AvailableSlot) {
    const topic = (this.topics[slot.slotId] ?? '').trim();
    if (!topic) {
      this.rowError.set({ id: slot.slotId, message: 'Seans konusu zorunludur.' });
      return;
    }
    this.run(slot.slotId, this.mentoring.reserveSlot(slot.slotId, topic), 'Seans rezerve edildi. Mentor toplantı bağlantısını ekleyecek.', () => {
      delete this.topics[slot.slotId];
    });
  }

  cancel(r: SchoolReservation) {
    if (!confirm(`${r.mentorName} ile seans iptal edilsin mi? Slot yeniden diğer okullara açılır.`)) return;
    this.run(r.reservationId, this.mentoring.cancelReservation(r.reservationId), 'Rezervasyon iptal edildi.');
  }

  startReview(r: SchoolReservation) {
    this.reviewingId.set(r.reservationId);
    this.reviewRating = 5;
    this.reviewComment = '';
    this.rowError.set(null);
  }

  cancelReview() {
    this.reviewingId.set(null);
  }

  submitReview(r: SchoolReservation) {
    const comment = this.reviewComment.trim();
    this.run(
      r.reservationId,
      this.mentoring.reviewSession(r.reservationId, this.reviewRating, comment || null),
      'Değerlendirmeniz için teşekkürler.',
      () => this.reviewingId.set(null)
    );
  }

  private run(id: string, request$: Observable<unknown>, success: string, onSuccess?: () => void) {
    this.busyId.set(id);
    this.rowError.set(null);
    this.message.set(null);
    request$.subscribe({
      next: () => {
        this.busyId.set(null);
        this.message.set(success);
        onSuccess?.();
        this.load();
      },
      error: (err: unknown) => {
        this.busyId.set(null);
        this.rowError.set({ id, message: getErrorMessages(err).join(' ') });
        // Slot başka okul tarafından alındıysa listeyi tazele
        if (err instanceof HttpErrorResponse && err.status === 409) this.load();
      }
    });
  }
}
