import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AdminService } from '../../core/services/admin.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { MentorActivity, SESSION_STATE_LABELS } from '../../core/models/admin.models';
import { stars } from '../../core/models/mentoring.models';

@Component({
  selector: 'app-admin-mentors',
  imports: [DatePipe, DecimalPipe, RouterLink],
  templateUrl: './admin-mentors.component.html',
  styleUrls: ['./admin-mentors.component.css']
})
export class AdminMentorsComponent implements OnInit {
  private adminService = inject(AdminService);

  mentors = signal<MentorActivity[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);
  expandedId = signal<string | null>(null);

  readonly stateLabels = SESSION_STATE_LABELS;
  readonly stars = stars;

  // Tüm mentorların toplamı
  totals = computed(() => {
    const list = this.mentors();
    const ratings = list.flatMap(m => m.sessions).filter(s => s.rating !== null).map(s => s.rating as number);
    return {
      mentors: list.length,
      verified: list.filter(m => m.isVerified).length,
      hours: list.reduce((sum, m) => sum + m.totalHours, 0),
      slots: list.reduce((sum, m) => sum + m.slotsOffered, 0),
      completed: list.reduce((sum, m) => sum + m.completedSessions, 0),
      upcoming: list.reduce((sum, m) => sum + m.upcomingSessions, 0),
      awaiting: list.reduce((sum, m) => sum + m.awaitingCompletion, 0),
      schools: new Set(list.flatMap(m => m.sessions.map(s => s.schoolName))).size,
      rating: ratings.length ? ratings.reduce((a, b) => a + b, 0) / ratings.length : null
    };
  });

  ngOnInit() {
    this.adminService.getMentorActivity().subscribe({
      next: data => {
        this.mentors.set(data);
        this.loading.set(false);
      },
      error: err => {
        this.error.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }

  toggle(id: string) {
    this.expandedId.update(current => (current === id ? null : id));
  }
}
