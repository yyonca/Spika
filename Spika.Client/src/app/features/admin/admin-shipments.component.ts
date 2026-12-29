import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { DonationService } from '../../core/services/donation.service';
import { getErrorMessages } from '../../core/utils/http-error';
import {
  Shipment,
  TRACKING_CHECK_LABELS,
  TrackingCheck,
  cargoLabel,
  cargoSite,
  statusLabel
} from '../../core/models/donation.models';

type Filter = 'overdue' | 'active' | 'all';

// Admin kargo izleme: yalnızca izler. 14 günden uzun bekleyen bağışlar gecikmiş sayılır ve en üstte durur.
// Takip numarası kontrolü isteğe bağlıdır ve bağışın ilerlemesini durdurmaz.
@Component({
  selector: 'app-admin-shipments',
  imports: [DatePipe],
  templateUrl: './admin-shipments.component.html',
  styleUrl: './admin-shipments.component.css'
})
export class AdminShipmentsComponent implements OnInit {
  private donationService = inject(DonationService);

  readonly statusLabel = statusLabel;
  readonly cargoLabel = cargoLabel;
  readonly cargoSite = cargoSite;
  readonly checkLabels = TRACKING_CHECK_LABELS;

  shipments = signal<Shipment[]>([]);
  loading = signal(true);
  loadError = signal<string | null>(null);
  filter = signal<Filter>('active');
  expanded = signal<string | null>(null);
  busyId = signal<string | null>(null);
  actionError = signal<string | null>(null);
  copiedId = signal<string | null>(null);

  private isActive = (s: Shipment) => s.status === 'AwaitingShipment' || s.status === 'Shipped';

  counts = computed(() => {
    const all = this.shipments();
    return {
      overdue: all.filter(s => s.isOverdue).length,
      awaiting: all.filter(s => s.status === 'AwaitingShipment').length,
      shipped: all.filter(s => s.status === 'Shipped').length,
      delivered: all.filter(s => s.status === 'Delivered').length,
      unchecked: all.filter(s => this.isActive(s) && s.trackingNumber && s.trackingCheck === 'NotChecked').length,
      active: all.filter(this.isActive).length,
      all: all.length
    };
  });

  visible = computed(() => {
    const f = this.filter();
    return this.shipments().filter(s => f === 'all' || (f === 'overdue' ? s.isOverdue : this.isActive(s)));
  });

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading.set(true);
    this.loadError.set(null);
    this.donationService.getShipments().subscribe({
      next: shipments => {
        this.shipments.set(shipments);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.loadError.set(getErrorMessages(err)[0]);
        this.loading.set(false);
      }
    });
  }

  toggle(id: string) {
    this.expanded.update(current => (current === id ? null : id));
  }

  copyTracking(s: Shipment) {
    if (!s.trackingNumber) return;
    navigator.clipboard?.writeText(s.trackingNumber).then(() => {
      this.copiedId.set(s.id);
      setTimeout(() => this.copiedId.set(null), 2000);
    });
  }

  setCheck(s: Shipment, status: TrackingCheck) {
    this.busyId.set(s.id);
    this.actionError.set(null);
    this.donationService.setTrackingCheck(s.id, status).subscribe({
      next: () => {
        this.busyId.set(null);
        this.load();
      },
      error: (err: unknown) => {
        this.busyId.set(null);
        this.actionError.set(getErrorMessages(err)[0]);
      }
    });
  }
}
