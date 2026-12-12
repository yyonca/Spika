import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api';
import { School, SchoolDetail } from '../models/school.models';

export interface SchoolFilters {
  search?: string;
  province?: string;
  type?: number | null;
}

export interface CreateSchoolRequest {
  name: string;
  type: number;
  studentCount: number;
  province: string;
  district: string;
  latitude: number;
  longitude: number;
}

@Injectable({ providedIn: 'root' })
export class SchoolService {
  private http = inject(HttpClient);
  private baseUrl = `${API_URL}/schools`;

  // Bağışçılar için: açık ihtiyacı olan doğrulanmış okullar
  getSchools(filters: SchoolFilters = {}): Observable<School[]> {
    let params = new HttpParams();
    if (filters.search) params = params.set('search', filters.search);
    if (filters.province) params = params.set('province', filters.province);
    if (filters.type !== null && filters.type !== undefined) params = params.set('type', filters.type);
    return this.http.get<School[]>(this.baseUrl, { params });
  }

  getSchool(id: string): Observable<SchoolDetail> {
    return this.http.get<SchoolDetail>(`${this.baseUrl}/${id}`);
  }

  getMySchool(): Observable<SchoolDetail> {
    return this.http.get<SchoolDetail>(`${this.baseUrl}/mine`);
  }

  createSchool(request: CreateSchoolRequest): Observable<string> {
    return this.http.post<string>(this.baseUrl, request);
  }
}
