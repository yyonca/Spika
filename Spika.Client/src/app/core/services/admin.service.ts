import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api';
import { AdminStats, PendingMentor, PendingSchool, School } from '../models/school.models';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private http = inject(HttpClient);
  private baseUrl = `${API_URL}/admin`;

  getStats(): Observable<AdminStats> {
    return this.http.get<AdminStats>(`${this.baseUrl}/stats`);
  }

  getPendingSchools(): Observable<PendingSchool[]> {
    return this.http.get<PendingSchool[]>(`${this.baseUrl}/schools/pending`);
  }

  // Harita için doğrulanmış ve onay bekleyen tüm okullar
  getAllSchools(): Observable<School[]> {
    return this.http.get<School[]>(`${this.baseUrl}/schools`);
  }

  verify(id: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/schools/${id}/verify`, {});
  }

  reject(id: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/schools/${id}/reject`, {});
  }

  getPendingMentors(): Observable<PendingMentor[]> {
    return this.http.get<PendingMentor[]>(`${this.baseUrl}/mentors/pending`);
  }

  verifyMentor(id: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/mentors/${id}/verify`, {});
  }
}
