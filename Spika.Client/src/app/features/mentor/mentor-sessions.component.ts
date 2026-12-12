import { Component } from '@angular/core';
import { EmptyTable, SchemaPreviewComponent } from '../../shared/schema-preview/schema-preview.component';

// Şemasal önizleme: okulların slot rezervasyonu ve seans değerlendirmesi henüz yazılmadı (vize sonrası).
@Component({
  selector: 'app-mentor-sessions',
  imports: [SchemaPreviewComponent],
  template: `
    <div class="container">
      <app-schema-preview [tables]="tables" />
    </div>
  `,
  // İlk tablonun üst boşluğu kaldırılır; sayfa doğrudan tablolarla başlar
  styles: `:host ::ng-deep app-schema-preview > .block:first-child { margin-top: 0; }`
})
export class MentorSessionsComponent {
  readonly tables: EmptyTable[] = [
    { title: 'Yaklaşan seanslar', columns: ['Tarih', 'Saat', 'Okul', 'Konu', 'Toplantı bağlantısı'] },
    { title: 'Değerlendirmeler', columns: ['Tarih', 'Okul', 'Puan', 'Yorum'] }
  ];
}
