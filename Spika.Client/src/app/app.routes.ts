import { Routes } from '@angular/router';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'giris', pathMatch: 'full' },
  {
    path: 'giris',
    loadComponent: () => import('./features/auth/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'kayit',
    loadComponent: () => import('./features/auth/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'bagisci/okullar',
    canActivate: [roleGuard],
    data: { roles: ['Donor'] },
    loadComponent: () => import('./features/donor/donor-schools.component').then(m => m.DonorSchoolsComponent)
  },
  {
    path: 'bagisci/okullar/:id',
    canActivate: [roleGuard],
    data: { roles: ['Donor'] },
    loadComponent: () => import('./features/donor/donate.component').then(m => m.DonateComponent)
  },
  {
    path: 'bagisci/kargo',
    canActivate: [roleGuard],
    data: { roles: ['Donor'] },
    loadComponent: () => import('./features/donor/donor-tracking.component').then(m => m.DonorTrackingComponent)
  },
  {
    path: 'okul/panel',
    canActivate: [roleGuard],
    data: { roles: ['SchoolManager'] },
    loadComponent: () => import('./features/school/school-panel.component').then(m => m.SchoolPanelComponent)
  },
  {
    path: 'okul/kayit',
    canActivate: [roleGuard],
    data: { roles: ['SchoolManager'] },
    loadComponent: () => import('./features/school/school-register.component').then(m => m.SchoolRegisterComponent)
  },
  {
    path: 'okul/mentorluk',
    canActivate: [roleGuard],
    data: { roles: ['SchoolManager'] },
    loadComponent: () => import('./features/school/school-mentoring.component').then(m => m.SchoolMentoringComponent)
  },
  {
    path: 'mentor',
    canActivate: [roleGuard],
    data: { roles: ['Mentor'] },
    loadComponent: () => import('./features/mentor/mentor-calendar.component').then(m => m.MentorCalendarComponent)
  },
  {
    path: 'mentor/seanslar',
    canActivate: [roleGuard],
    data: { roles: ['Mentor'] },
    loadComponent: () => import('./features/mentor/mentor-sessions.component').then(m => m.MentorSessionsComponent)
  },
  {
    path: 'admin/dogrulama',
    canActivate: [roleGuard],
    data: { roles: ['Admin'] },
    loadComponent: () => import('./features/admin/admin-verification.component').then(m => m.AdminVerificationComponent)
  },
  {
    path: 'admin/lojistik',
    canActivate: [roleGuard],
    data: { roles: ['Admin'] },
    loadComponent: () => import('./features/admin/admin-logistics.component').then(m => m.AdminLogisticsComponent)
  },
  { path: '**', redirectTo: 'giris' }
];
