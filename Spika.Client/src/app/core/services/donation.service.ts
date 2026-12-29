import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api';
import {
  CreateDonationRequest,
  CreateDonationResult,
  IncomingDonation,
  MyDonation,
  Shipment,
  TrackingCheck
} from '../models/donation.models';

@Injectable({ providedIn: 'root' })
export class DonationService {
  private http = inject(HttpClient);

  // Bağışçı
  create(request: CreateDonationRequest): Observable<CreateDonationResult> {
    return this.http.post<CreateDonationResult>(`${API_URL}/donations`, request);
  }

  getMine(): Observable<MyDonation[]> {
    return this.http.get<MyDonation[]>(`${API_URL}/donations/mine`);
  }

  setTracking(id: string, cargoCompany: number, trackingNumber: string): Observable<void> {
    return this.http.put<void>(`${API_URL}/donations/${id}/tracking`, { cargoCompany, trackingNumber });
  }

  cancel(id: string): Observable<void> {
    return this.http.post<void>(`${API_URL}/donations/${id}/cancel`, {});
  }

  // Okul
  getIncoming(): Observable<IncomingDonation[]> {
    return this.http.get<IncomingDonation[]>(`${API_URL}/school/donations`);
  }

  receive(id: string, packageCode: string): Observable<void> {
    return this.http.post<void>(`${API_URL}/school/donations/${id}/receive`, { packageCode });
  }

  reject(id: string, packageCode: string, reason: string): Observable<void> {
    return this.http.post<void>(`${API_URL}/school/donations/${id}/reject`, { packageCode, reason });
  }

  // Admin
  getShipments(): Observable<Shipment[]> {
    return this.http.get<Shipment[]>(`${API_URL}/admin/shipments`);
  }

  setTrackingCheck(id: string, status: TrackingCheck): Observable<void> {
    const value = { NotChecked: 0, Verified: 1, Invalid: 2 }[status];
    return this.http.put<void>(`${API_URL}/admin/shipments/${id}/tracking-check`, { status: value });
  }
}
