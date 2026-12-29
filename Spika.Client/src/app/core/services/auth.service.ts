import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Router } from '@angular/router';
import { API_URL } from '../api';

export interface AuthResponse {
  id: string;
  fullName: string;
  email: string;
  role: string;
  token: string;
}

// Kayıt formunda MEB adresinin ait olduğu okul (backend MebSchoolLookupDto)
export interface MebSchoolLookup {
  institutionCode: string;
  name: string;
  type: string;
  province: string;
  district: string;
  address: string | null;
  studentCount: number | null;
  isRegistered: boolean;
}

export interface DevUser {
  id: string;
  fullName: string;
  email: string;
  role: string;
  password: string;
  note: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

// Backend UserRole enum'u: 0 SchoolManager, 1 Donor, 2 Mentor (Admin kayıtta seçilemez)
export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
  role: number;
}

export interface RegisterSchoolManagerRequest {
  fullName: string;
  email: string;
  password: string;
  studentCount: number;
  address: string;
}

export interface RegisterMentorRequest {
  fullName: string;
  email: string;
  password: string;
  expertise: string;
  gradeLevels: string;
}

const STORAGE_KEY = 'spika_user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private apiUrl = `${API_URL}/auth`;

  currentUser = signal<AuthResponse | null>(this.getStoredUser());

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.authenticate(this.http.post<AuthResponse>(`${this.apiUrl}/login`, request));
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.authenticate(this.http.post<AuthResponse>(`${this.apiUrl}/register`, request));
  }

  // Okul yetkilisi kaydı: kullanıcıyla birlikte okulu da (onay bekleyen olarak) oluşturur
  registerSchoolManager(request: RegisterSchoolManagerRequest): Observable<AuthResponse> {
    return this.authenticate(this.http.post<AuthResponse>(`${this.apiUrl}/register-school`, request));
  }

  // MEB adresinin hangi okula ait olduğunu sorgular; listede yoksa 404 döner
  lookupMebSchool(email: string): Observable<MebSchoolLookup> {
    return this.http.get<MebSchoolLookup>(`${this.apiUrl}/meb-school`, { params: { email } });
  }

  // Mentor kaydı: kullanıcıyla birlikte mentor profilini oluşturur
  registerMentor(request: RegisterMentorRequest): Observable<AuthResponse> {
    return this.authenticate(this.http.post<AuthResponse>(`${this.apiUrl}/register-mentor`, request));
  }

  // Geliştirme kolaylığı: demo kullanıcılarını listeler ve parolasız giriş yapar (yalnızca Development)
  getDevUsers(): Observable<DevUser[]> {
    return this.http.get<DevUser[]>(`${API_URL}/dev/users`);
  }

  devLogin(userId: string): Observable<AuthResponse> {
    return this.authenticate(this.http.post<AuthResponse>(`${API_URL}/dev/login/${userId}`, {}));
  }

  logout() {
    localStorage.removeItem(STORAGE_KEY);
    this.currentUser.set(null);
    this.router.navigate(['/giris']);
  }

  getToken(): string | null {
    return this.currentUser()?.token ?? null;
  }

  // Başarılı giriş/kayıt yanıtını oturum olarak saklar
  private authenticate(request$: Observable<AuthResponse>): Observable<AuthResponse> {
    return request$.pipe(
      tap(response => {
        localStorage.setItem(STORAGE_KEY, JSON.stringify(response));
        this.currentUser.set(response);
      })
    );
  }

  private getStoredUser(): AuthResponse | null {
    if (typeof localStorage === 'undefined') return null; // SSR'da localStorage yok
    try {
      const userJson = localStorage.getItem(STORAGE_KEY);
      return userJson ? (JSON.parse(userJson) as AuthResponse) : null;
    } catch {
      return null;
    }
  }
}
