import { Component } from '@angular/core';
import { EmptyTable, SchemaPreviewComponent } from '../../shared/schema-preview/schema-preview.component';

// Şemasal önizleme: okulun mentor slotu rezerve etmesi ve seansı değerlendirmesi henüz yazılmadı (vize sonrası).
@Component({
  selector: 'app-school-mentoring',
  imports: [SchemaPreviewComponent],
  template: `
    <div class="container">
      <app-schema-preview [tables]="tables" />
    </div>
  `,
  // İlk tablonun üst boşluğu kaldırılır; sayfa doğrudan tablolarla başlar
  styles: `:host ::ng-deep app-schema-preview > .block:first-child { margin-top: 0; }`
})
export class SchoolMentoringComponent {
  readonly tables: EmptyTable[] = [
    { title: 'Açık mentor slotları', columns: ['Mentor', 'Uzmanlık', 'Tarih', 'Saat', 'İşlem'] },
    { title: 'Rezervasyonlarım', columns: ['Tarih', 'Mentor', 'Konu', 'Toplantı bağlantısı', 'Değerlendirme'] }
  ];
}
