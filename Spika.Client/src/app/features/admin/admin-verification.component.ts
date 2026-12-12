import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { AdminService } from '../../core/services/admin.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { AdminStats, PendingMentor, PendingSchool, School } from '../../core/models/school.models';
import { SchoolMapComponent } from '../../shared/school-map/school-map.component';

@Component({
  selector: 'app-admin-verification',
  imports: [DatePipe, SchoolMapComponent],
  templateUrl: './admin-verification.component.html',
  styleUrls: ['./admin-verification.component.css']
})
export class AdminVerificationComponent implements OnInit {
  private adminService = inject(AdminService);

  stats = signal<AdminStats | null>(null);
  pendingSchools = signal<PendingSchool[]>([]);
  pendingMentors = signal<PendingMentor[]>([]);
  allSchools = signal<School[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);
  busyId = signal<string | null>(null);

  ngOnInit() {
    this.load();
  }

  load() {
    this.error.set(null);

    this.adminService.getStats().subscribe({
      next: data => this.stats.set(data),
      error: err => this.error.set(getErrorMessages(err)[0])
    });

    this.adminService.getPendingSchools().subscribe({
      next: data => {
        this.pendingSchools.set(data);
        this.loading.set(false);
      },
      error: err => {
        this.error.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });

    this.adminService.getPendingMentors().subscribe({
      next: data => this.pendingMentors.set(data),
      error: err => this.error.set(getErrorMessages(err)[0])
    });

    this.adminService.getAllSchools().subscribe({
      next: data => this.allSchools.set(data),
      error: err => this.error.set(getErrorMessages(err)[0])
    });
  }

  verifyMentor(id: string) {
    this.busyId.set(id);
    this.adminService.verifyMentor(id).subscribe({
      next: () => {
        this.busyId.set(null);
        this.load();
      },
      error: err => {
        this.busyId.set(null);
        this.error.set(getErrorMessages(err)[0]);
      }
    });
  }

  verify(id: string, isVerified: boolean) {
    this.busyId.set(id);
    const request$ = isVerified ? this.adminService.verify(id) : this.adminService.reject(id);
    request$.subscribe({
      next: () => {
        this.busyId.set(null);
        this.load();
      },
      error: err => {
        this.busyId.set(null);
        this.error.set(getErrorMessages(err)[0]);
      }
    });
  }
}
