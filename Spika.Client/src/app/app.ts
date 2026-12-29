import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/services/auth.service';
import { LogoComponent } from './shared/logo/logo.component';

interface NavLink { path: string; label: string; soon?: boolean; }

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive, LogoComponent],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('Spika.Client');
  protected readonly authService = inject(AuthService);

  protected readonly roleLabels: Record<string, string> = {
    Admin: 'Yönetici',
    SchoolManager: 'Okul Yöneticisi',
    Mentor: 'Mentor',
    Donor: 'Bağışçı'
  };

  // "soon" işaretli sayfalar şemasal önizlemedir; henüz veri bağlı değil
  protected readonly navLinks: Record<string, NavLink[]> = {
    Admin: [
      { path: '/admin/genel', label: 'Genel bakış' },
      { path: '/admin/mentorlar', label: 'Mentorlar' },
      { path: '/admin/okul-listesi', label: 'MEB okul listesi' },
      { path: '/admin/dogrulama', label: 'Doğrulama' },
      { path: '/admin/kargo', label: 'Kargo izleme' }
    ],
    SchoolManager: [
      { path: '/okul/panel', label: 'Okul paneli' },
      { path: '/okul/bagislar', label: 'Gelen bağışlar' },
      { path: '/okul/mentorluk', label: 'Mentorluk' }
    ],
    Mentor: [
      { path: '/mentor', label: 'Takvim' },
      { path: '/mentor/seanslar', label: 'Seanslarım' }
    ],
    Donor: [
      { path: '/bagisci/okullar', label: 'Okullar' },
      { path: '/bagisci/bagislarim', label: 'Bağışlarım' }
    ]
  };

  logout() {
    this.authService.logout();
  }
}
