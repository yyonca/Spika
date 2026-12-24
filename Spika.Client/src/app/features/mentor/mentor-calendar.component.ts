import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { MentoringService } from '../../core/services/mentoring.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { MentorProfile, MentorSlot, SLOT_STATUS_LABELS } from '../../core/models/mentoring.models';

interface CalendarDay {
  date: Date;
  isToday: boolean;
  slots: MentorSlot[];
}

const DAY_MS = 24 * 60 * 60 * 1000;

// Tarihi yerel saatle yyyy-MM-dd biçimine çevirir (input[type=date] değeri)
function toDateInput(d: Date): string {
  const pad = (n: number) => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
}

function startOfWeek(d: Date): Date {
  const day = new Date(d.getFullYear(), d.getMonth(), d.getDate());
  const offset = (day.getDay() + 6) % 7; // Pazartesi = 0
  day.setDate(day.getDate() - offset);
  return day;
}

@Component({
  selector: 'app-mentor-calendar',
  imports: [DatePipe, DecimalPipe, ReactiveFormsModule],
  templateUrl: './mentor-calendar.component.html',
  styleUrls: ['./mentor-calendar.component.css']
})
export class MentorCalendarComponent implements OnInit {
  private fb = inject(FormBuilder);
  private mentoring = inject(MentoringService);

  readonly statusLabels = SLOT_STATUS_LABELS;
  readonly legend = [
    { cls: 'Open', label: 'Açık slot' },
    { cls: 'Booked', label: 'Rezerve edildi' },
    { cls: 'Completed', label: 'Tamamlandı' },
    { cls: 'Expired', label: 'Boş geçti' }
  ];

  profile = signal<MentorProfile | null>(null);
  slots = signal<MentorSlot[]>([]);
  loading = signal(true);
  loadError = signal<string | null>(null);

  weekStart = signal(startOfWeek(new Date()));
  showForm = signal(false);
  saving = signal(false);
  formErrors = signal<string[]>([]);
  successMessage = signal<string | null>(null);
  deletingId = signal<string | null>(null);
  actionError = signal<string | null>(null);

  readonly minDate = toDateInput(new Date());

  slotForm = this.fb.nonNullable.group({
    date: [toDateInput(new Date(Date.now() + DAY_MS)), Validators.required],
    start: ['10:00', Validators.required],
    end: ['11:00', Validators.required]
  });

  weekEnd = computed(() => new Date(this.weekStart().getTime() + 6 * DAY_MS));

  days = computed<CalendarDay[]>(() => {
    const today = toDateInput(new Date());
    return Array.from({ length: 7 }, (_, i) => {
      const date = new Date(this.weekStart());
      date.setDate(date.getDate() + i);
      const key = toDateInput(date);
      return {
        date,
        isToday: key === today,
        slots: this.slots().filter(s => toDateInput(new Date(s.startTime)) === key)
      };
    });
  });

  weekHasSlots = computed(() => this.days().some(d => d.slots.length > 0));

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading.set(true);
    this.loadError.set(null);
    forkJoin({ profile: this.mentoring.getProfile(), slots: this.mentoring.getMySlots() }).subscribe({
      next: ({ profile, slots }) => {
        this.profile.set(profile);
        this.slots.set(slots);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.loadError.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }

  shiftWeek(weeks: number) {
    const next = new Date(this.weekStart());
    next.setDate(next.getDate() + weeks * 7);
    this.weekStart.set(next);
  }

  thisWeek() {
    this.weekStart.set(startOfWeek(new Date()));
  }

  toggleForm() {
    this.showForm.update(v => !v);
    this.formErrors.set([]);
    this.successMessage.set(null);
  }

  submit() {
    if (this.slotForm.invalid) return;
    const { date, start, end } = this.slotForm.getRawValue();
    // Tarayıcı yerel saatiyle yorumlanır, servis UTC'ye çevirip gönderir
    const startTime = new Date(`${date}T${start}`);
    const endTime = new Date(`${date}T${end}`);

    if (endTime <= startTime) {
      this.formErrors.set(['Bitiş saati başlangıçtan sonra olmalıdır.']);
      return;
    }

    this.saving.set(true);
    this.formErrors.set([]);
    this.successMessage.set(null);

    this.mentoring.createSlot(startTime, endTime).subscribe({
      next: () => {
        this.saving.set(false);
        this.successMessage.set('Slot açıldı. Okullar artık bu saati rezerve edebilir.');
        this.weekStart.set(startOfWeek(startTime));
        this.load();
      },
      error: (err: unknown) => {
        this.saving.set(false);
        this.formErrors.set(getErrorMessages(err));
      }
    });
  }

  deleteSlot(slot: MentorSlot) {
    if (!confirm('Bu boş slot silinsin mi?')) return;
    this.deletingId.set(slot.id);
    this.actionError.set(null);
    this.mentoring.deleteSlot(slot.id).subscribe({
      next: () => {
        this.deletingId.set(null);
        this.load();
      },
      error: (err: unknown) => {
        this.deletingId.set(null);
        this.actionError.set(getErrorMessages(err)[0]);
      }
    });
  }
}
