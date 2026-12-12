import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SchoolMapComponent } from '../../shared/school-map/school-map.component';
import { SchoolService } from '../../core/services/school.service';
import { DonationService } from '../../core/services/donation.service';
import { getErrorMessages } from '../../core/utils/http-error';
import {
  DONATION_STATUS_LABELS,
  MyDonation,
  NeedScoreFactor,
  SCHOOL_TYPES,
  School,
  deliveryMethodLabel,
  itemConditionLabel,
  schoolTypeLabel
} from '../../core/models/school.models';

@Component({
  selector: 'app-donor-schools',
  imports: [FormsModule, RouterLink, DatePipe, SchoolMapComponent],
  templateUrl: './donor-schools.component.html',
  styleUrls: ['./donor-schools.component.css']
})
export class DonorSchoolsComponent implements OnInit {
  private schoolService = inject(SchoolService);
  private donationService = inject(DonationService);

  readonly schoolTypes = SCHOOL_TYPES;
  readonly typeLabel = schoolTypeLabel;
  readonly statusLabels = DONATION_STATUS_LABELS;
  readonly deliveryLabel = deliveryMethodLabel;
  readonly conditionLabel = itemConditionLabel;

  schools = signal<School[]>([]);
  donations = signal<MyDonation[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);
  search = '';
  province = '';
  type: number | null = null;

  // Kartta puana en çok katkı yapan iki gerekçe gösterilir
  topFactors(factors: NeedScoreFactor[]) {
    return [...factors].filter(f => f.points > 0).sort((a, b) => b.points - a.points).slice(0, 2);
  }

  ngOnInit() {
    this.loadSchools();
    this.donationService.getMine().subscribe({
      next: data => this.donations.set(data),
      error: () => this.donations.set([])
    });
  }

  // API yalnızca açık ihtiyacı olan doğrulanmış okulları döner
  loadSchools() {
    this.loading.set(true);
    this.error.set(null);
    this.schoolService.getSchools({ search: this.search, province: this.province, type: this.type }).subscribe({
      next: data => {
        this.schools.set(data);
        this.loading.set(false);
      },
      error: err => {
        this.error.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }
}
