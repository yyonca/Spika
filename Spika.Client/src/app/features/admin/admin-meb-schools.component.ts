import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, debounceTime } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AdminService } from '../../core/services/admin.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { MebDistrictOption, MebSchoolFilter, MebSchoolPage, percent } from '../../core/models/admin.models';
import { schoolTypeLabel } from '../../core/models/school.models';

@Component({
  selector: 'app-admin-meb-schools',
  imports: [DecimalPipe, FormsModule],
  templateUrl: './admin-meb-schools.component.html',
  styleUrls: ['./admin-meb-schools.component.css']
})
export class AdminMebSchoolsComponent implements OnInit {
  private adminService = inject(AdminService);
  private searchInput = new Subject<void>();

  data = signal<MebSchoolPage | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);

  // Filtreler; ilçe seçimi "il|ilçe" biçiminde tutulur (aynı adlı ilçeler farklı illerde olabilir)
  districtKey = '';
  search = '';
  registered: boolean | null = null;
  noInternet = false;
  noComputerLab = false;
  sort: 'sege' | 'students' | 'name' = 'sege';
  page = 1;
  readonly pageSize = 25;

  readonly typeLabel = schoolTypeLabel;
  readonly percent = percent;

  totalPages = computed(() => {
    const d = this.data();
    return d ? Math.max(1, Math.ceil(d.totalCount / d.pageSize)) : 1;
  });

  // İlçe listesi il adına göre gruplanır
  provinces = computed(() => {
    const groups = new Map<string, MebDistrictOption[]>();
    for (const d of this.data()?.districts ?? []) {
      groups.set(d.province, [...(groups.get(d.province) ?? []), d]);
    }
    return [...groups.entries()].map(([province, districts]) => ({ province, districts }));
  });

  constructor() {
    this.searchInput.pipe(debounceTime(300), takeUntilDestroyed()).subscribe(() => this.reload());
  }

  ngOnInit() {
    this.load();
  }

  onSearch() {
    this.searchInput.next();
  }

  // Filtre değişince ilk sayfaya dönülür
  reload() {
    this.page = 1;
    this.load();
  }

  goTo(page: number) {
    this.page = Math.min(Math.max(1, page), this.totalPages());
    this.load();
  }

  load() {
    this.loading.set(true);
    this.error.set(null);
    const [province, district] = this.districtKey ? this.districtKey.split('|') : [undefined, undefined];
    const filter: MebSchoolFilter = {
      province,
      district,
      search: this.search.trim(),
      registered: this.registered,
      noInternet: this.noInternet,
      noComputerLab: this.noComputerLab,
      sort: this.sort,
      page: this.page,
      pageSize: this.pageSize
    };
    this.adminService.getMebSchools(filter).subscribe({
      next: data => {
        this.data.set(data);
        this.loading.set(false);
      },
      error: err => {
        this.error.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }
}
