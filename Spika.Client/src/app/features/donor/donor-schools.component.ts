import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SchoolMapComponent } from '../../shared/school-map/school-map.component';
import { SchoolService } from '../../core/services/school.service';
import { getErrorMessages } from '../../core/utils/http-error';
import {
  NeedScoreFactor,
  SCHOOL_TYPES,
  School,
  schoolTypeLabel
} from '../../core/models/school.models';

@Component({
  selector: 'app-donor-schools',
  imports: [FormsModule, RouterLink, SchoolMapComponent],
  templateUrl: './donor-schools.component.html',
  styleUrls: ['./donor-schools.component.css']
})
export class DonorSchoolsComponent implements OnInit {
  private schoolService = inject(SchoolService);

  readonly schoolTypes = SCHOOL_TYPES;
  readonly typeLabel = schoolTypeLabel;

  schools = signal<School[]>([]);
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
