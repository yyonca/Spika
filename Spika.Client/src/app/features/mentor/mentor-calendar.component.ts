import { Component } from '@angular/core';

// Şemasal önizleme: takvim ve istatistikler yalnızca görünüm içindir, tıklanmaz; veriler sonraki sürümde bağlanacak.
@Component({
  selector: 'app-mentor-calendar',
  templateUrl: './mentor-calendar.component.html',
  styleUrls: ['./mentor-calendar.component.css']
})
export class MentorCalendarComponent {
  readonly days = ['Pazartesi', 'Salı', 'Çarşamba', 'Perşembe', 'Cuma'];
  readonly hours = ['10:00', '11:00', '13:00', '14:00', '15:00', '16:00'];

  readonly stats = [
    { label: 'Açık slot', value: '0' },
    { label: 'Tamamlanan seans', value: '0' },
    { label: 'Gönüllülük saati', value: '0 sa' },
    { label: 'Ortalama puan', value: '–' }
  ];

  readonly legend = [
    { cls: 'open', label: 'Açık slot' },
    { cls: 'booked', label: 'Rezerve edildi' },
    { cls: 'done', label: 'Tamamlandı' }
  ];
}
