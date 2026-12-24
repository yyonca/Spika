import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Observable } from 'rxjs';
import { MentoringService } from '../../core/services/mentoring.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { MentorSession, stars } from '../../core/models/mentoring.models';

@Component({
  selector: 'app-mentor-sessions',
  imports: [DatePipe],
  templateUrl: './mentor-sessions.component.html',
  styleUrls: ['./mentor-sessions.component.css']
})
export class MentorSessionsComponent implements OnInit {
  private mentoring = inject(MentoringService);

  readonly stars = stars;

  sessions = signal<MentorSession[]>([]);
  loading = signal(true);
  loadError = signal<string | null>(null);
  busyId = signal<string | null>(null);
  rowError = signal<{ id: string; message: string } | null>(null);
  message = signal<string | null>(null);

  upcoming = computed(() => this.sessions().filter(s => !s.isCompleted));
  completed = computed(() =>
    this.sessions()
      .filter(s => s.isCompleted)
      .sort((a, b) => b.startTime.localeCompare(a.startTime))
  );

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading.set(true);
    this.loadError.set(null);
    this.mentoring.getSessions().subscribe({
      next: sessions => {
        this.sessions.set(sessions);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.loadError.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }

  hasStarted(s: MentorSession): boolean {
    return new Date(s.startTime).getTime() <= Date.now();
  }

  saveLink(s: MentorSession, value: string) {
    this.run(s, this.mentoring.setMeetingLink(s.reservationId, value.trim()), 'Toplantı bağlantısı kaydedildi.');
  }

  complete(s: MentorSession) {
    if (!confirm(`${s.schoolName} ile seans tamamlandı olarak işaretlensin mi? Süre gönüllülük saatinize eklenir.`)) return;
    this.run(s, this.mentoring.completeSession(s.reservationId), 'Seans tamamlandı. Okul artık değerlendirme yapabilir.');
  }

  errorFor(s: MentorSession): string | null {
    const e = this.rowError();
    return e && e.id === s.reservationId ? e.message : null;
  }

  private run(s: MentorSession, request$: Observable<void>, success: string) {
    this.busyId.set(s.reservationId);
    this.rowError.set(null);
    this.message.set(null);
    request$.subscribe({
      next: () => {
        this.busyId.set(null);
        this.message.set(success);
        this.load();
      },
      error: (err: unknown) => {
        this.busyId.set(null);
        this.rowError.set({ id: s.reservationId, message: getErrorMessages(err).join(' ') });
      }
    });
  }
}
