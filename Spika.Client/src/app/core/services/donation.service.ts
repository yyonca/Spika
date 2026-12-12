import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api';
import { CreateDonationRequest, MyDonation } from '../models/school.models';

@Injectable({ providedIn: 'root' })
export class DonationService {
  private http = inject(HttpClient);
  private baseUrl = `${API_URL}/donations`;

  create(request: CreateDonationRequest): Observable<{ packageCode: string }> {
    return this.http.post<{ packageCode: string }>(this.baseUrl, request);
  }

  getMine(): Observable<MyDonation[]> {
    return this.http.get<MyDonation[]>(`${this.baseUrl}/mine`);
  }
}
