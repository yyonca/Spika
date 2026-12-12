import { Component, ElementRef, OnDestroy, afterNextRender, effect, inject, input, signal, viewChild } from '@angular/core';
import type * as Leaflet from 'leaflet';
import { SchoolService } from '../../core/services/school.service';
import { getErrorMessages } from '../../core/utils/http-error';
import {
  NEED_STATUS_LABELS,
  School,
  SchoolDetail,
  needCategoryLabel,
  schoolTypeLabel
} from '../../core/models/school.models';

// Okulları Türkiye haritası üzerinde gösterir. Doğrulanmış okullar mavi, onay bekleyenler turuncu.
// Bir noktaya tıklanınca okulun ayrıntıları ve ihtiyaçları haritanın üstündeki kartta açılır.
@Component({
  selector: 'app-school-map',
  templateUrl: './school-map.component.html',
  styleUrl: './school-map.component.css',
  host: { style: 'display: block' }
})
export class SchoolMapComponent implements OnDestroy {
  private schoolService = inject(SchoolService);

  schools = input<School[]>([]);
  private mapEl = viewChild.required<ElementRef<HTMLElement>>('mapEl');

  readonly typeLabel = schoolTypeLabel;
  readonly categoryLabel = needCategoryLabel;
  readonly statusLabels = NEED_STATUS_LABELS;

  selected = signal<School | null>(null);
  detail = signal<SchoolDetail | null>(null);
  detailLoading = signal(false);
  detailError = signal<string | null>(null);

  private L?: typeof Leaflet;
  private map?: Leaflet.Map;
  private markers?: Leaflet.LayerGroup;

  constructor() {
    // Leaflet `window` kullandığı için yalnızca tarayıcıda (SSR dışında) yüklenir
    afterNextRender(() => this.initMap());
    effect(() => this.updateMarkers(this.schools()));
  }

  ngOnDestroy() {
    this.map?.remove();
  }

  close() {
    this.selected.set(null);
    this.detail.set(null);
  }

  private select(school: School) {
    this.selected.set(school);
    this.detail.set(null);
    this.detailError.set(null);
    this.detailLoading.set(true);

    this.schoolService.getSchool(school.id).subscribe({
      next: detail => {
        // Kullanıcı bu arada başka bir okula tıkladıysa eski yanıtı yok say
        if (this.selected()?.id !== school.id) return;
        this.detail.set(detail);
        this.detailLoading.set(false);
      },
      error: (err: unknown) => {
        if (this.selected()?.id !== school.id) return;
        this.detailError.set(getErrorMessages(err)[0]);
        this.detailLoading.set(false);
      }
    });
  }

  private async initMap() {
    // Leaflet CommonJS paket olduğu için dev server'da modül `default` altında gelebilir
    const leaflet = await import('leaflet');
    this.L = ((leaflet as unknown as { default?: typeof Leaflet }).default ?? leaflet) as typeof Leaflet;

    this.map = this.L.map(this.mapEl().nativeElement, {
      zoomControl: true
    }).setView([39.0, 35.2433], 6); // Türkiye'nin merkez koordinatları

    this.L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 18,
      attribution: '© OpenStreetMap katkıda bulunanlar'
    }).addTo(this.map);

    this.markers = this.L.layerGroup().addTo(this.map);
    this.updateMarkers(this.schools());
  }

  private updateMarkers(schools: School[]) {
    if (!this.L || !this.markers) return;

    this.markers.clearLayers();

    schools.forEach(school => {
      if (!school.latitude || !school.longitude) return;

      // Okul adı kullanıcı girdisidir; HTML olarak değil düz metin olarak eklenir
      const tooltip = document.createElement('span');
      tooltip.textContent = school.name;

      this.L!.circleMarker([school.latitude, school.longitude], {
        radius: 8,
        fillColor: school.isVerified ? '#1F5FAD' : '#F59E0B',
        color: '#ffffff',
        weight: 1.5,
        opacity: 1,
        fillOpacity: 0.9
      })
        .bindTooltip(tooltip, { direction: 'top', offset: [0, -6] })
        .on('click', () => this.select(school))
        .addTo(this.markers!);
    });
  }
}
