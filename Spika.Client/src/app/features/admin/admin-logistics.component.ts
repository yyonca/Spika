import { Component } from '@angular/core';
import { EmptyTable, SchemaPreviewComponent } from '../../shared/schema-preview/schema-preview.component';

// Şemasal önizleme: depo, teslimat rotası ve bağış durum akışı henüz yazılmadı (vize sonrası).
@Component({
  selector: 'app-admin-logistics',
  imports: [SchemaPreviewComponent],
  templateUrl: './admin-logistics.component.html',
  styleUrl: './admin-logistics.component.css'
})
export class AdminLogisticsComponent {
  readonly flow = ['Oluşturuldu', 'Depoda', 'Kontrol edildi', 'Yolda', 'Teslim edildi'];
  readonly exits = ['Depoda reddedildi', 'Okul reddetti', 'İptal edildi'];

  readonly tables: EmptyTable[] = [
    { title: 'Depolar', columns: ['Depo', 'İl', 'Konum', 'Bekleyen bağış'] },
    { title: 'Teslimat rotaları', columns: ['Depo', 'Tarih', 'Durak sayısı', 'Toplam km', 'Durum'] },
    { title: 'Bağış durum geçmişi', columns: ['Paket kodu', 'Eski durum', 'Yeni durum', 'Değiştiren', 'Neden', 'Tarih'] }
  ];
}
