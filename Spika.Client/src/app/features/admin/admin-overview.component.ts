import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AdminService } from '../../core/services/admin.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { SCHOOL_STATUS_LABELS, SystemOverview, percent } from '../../core/models/admin.models';

@Component({
  selector: 'app-admin-overview',
  imports: [DecimalPipe, RouterLink],
  templateUrl: './admin-overview.component.html',
  styleUrls: ['./admin-overview.component.css']
})
export class AdminOverviewComponent implements OnInit {
  private adminService = inject(AdminService);

  overview = signal<SystemOverview | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);

  readonly statusLabels = SCHOOL_STATUS_LABELS;
  readonly percent = percent;

  // Bağış durum dağılımı çubuğu: sıfır olan durumlar gösterilmez
  donationSegments = computed(() => {
    const d = this.overview()?.donations;
    if (!d || d.total === 0) return [];
    return [
      { key: 'AwaitingShipment', label: 'Kargo bekliyor', value: d.awaitingShipment },
      { key: 'Shipped', label: 'Yolda', value: d.shipped },
      { key: 'Delivered', label: 'Teslim edildi', value: d.delivered },
      { key: 'RejectedBySchool', label: 'Reddedildi', value: d.rejectedBySchool },
      { key: 'Cancelled', label: 'İptal', value: d.cancelled }
    ].filter(s => s.value > 0).map(s => ({ ...s, width: (s.value / d.total) * 100 }));
  });

  ngOnInit() {
    this.adminService.getOverview().subscribe({
      next: data => {
        this.overview.set(data);
        this.loading.set(false);
      },
      error: err => {
        this.error.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }
}
