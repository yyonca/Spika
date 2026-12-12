import { Component } from '@angular/core';

// Şemasal önizleme: kargo takibi yalnızca görünüm içindir, tıklanmaz.
// Bağış durumu geçişleri (depo, kontrol, yol, teslim) yazıldığında veriler bağlanacak.
@Component({
  selector: 'app-donor-tracking',
  templateUrl: './donor-tracking.component.html',
  styleUrl: './donor-tracking.component.css'
})
export class DonorTrackingComponent {
  readonly steps = [
    { label: 'Oluşturuldu', hint: 'Paket kodu verildi' },
    { label: 'Depoda', hint: 'Kargo depoya ulaştı' },
    { label: 'Kontrol edildi', hint: 'Kabul koşulları kontrol edildi' },
    { label: 'Yolda', hint: 'Teslimat rotasına eklendi' },
    { label: 'Teslim edildi', hint: 'Okul teslim aldı' }
  ];

  readonly details = ['Okul', 'Teslim yöntemi', 'Depo', 'Teslimat rotası', 'Tahmini teslim'];
}
