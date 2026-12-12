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
      { path: '/admin/dogrulama', label: 'Doğrulama' },
      { path: '/admin/lojistik', label: 'Lojistik', soon: true }
    ],
    SchoolManager: [
      { path: '/okul/panel', label: 'Okul paneli' },
      { path: '/okul/mentorluk', label: 'Mentorluk', soon: true }
    ],
    Mentor: [
      { path: '/mentor', label: 'Takvim', soon: true },
      { path: '/mentor/seanslar', label: 'Seanslarım', soon: true }
    ],
    Donor: [
      { path: '/bagisci/okullar', label: 'Okullar' },
      { path: '/bagisci/kargo', label: 'Kargo takibi', soon: true }
    ]
  };

  logout() {
    this.authService.logout();
  }
}
