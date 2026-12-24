import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api';
import {
  AvailableSlot,
  MentorProfile,
  MentorSession,
  MentorSlot,
  SchoolReservation
} from '../models/mentoring.models';

@Injectable({ providedIn: 'root' })
export class MentoringService {
  private http = inject(HttpClient);
  private mentorUrl = `${API_URL}/mentor`;
  private schoolUrl = `${API_URL}/school/mentoring`;

  // Mentor tarafı
  getProfile(): Observable<MentorProfile> {
    return this.http.get<MentorProfile>(`${this.mentorUrl}/profile`);
  }

  getMySlots(): Observable<MentorSlot[]> {
    return this.http.get<MentorSlot[]>(`${this.mentorUrl}/slots`);
  }

  createSlot(startTime: Date, endTime: Date): Observable<string> {
    return this.http.post<string>(`${this.mentorUrl}/slots`, {
      startTime: startTime.toISOString(),
      endTime: endTime.toISOString()
    });
  }

  deleteSlot(id: string): Observable<void> {
    return this.http.delete<void>(`${this.mentorUrl}/slots/${id}`);
  }

  getSessions(): Observable<MentorSession[]> {
    return this.http.get<MentorSession[]>(`${this.mentorUrl}/sessions`);
  }

  setMeetingLink(reservationId: string, meetingLink: string): Observable<void> {
    return this.http.put<void>(`${this.mentorUrl}/sessions/${reservationId}/meeting-link`, { meetingLink });
  }

  completeSession(reservationId: string): Observable<void> {
    return this.http.post<void>(`${this.mentorUrl}/sessions/${reservationId}/complete`, {});
  }

  // Okul tarafı
  getAvailableSlots(): Observable<AvailableSlot[]> {
    return this.http.get<AvailableSlot[]>(`${this.schoolUrl}/slots`);
  }

  reserveSlot(slotId: string, topic: string): Observable<string> {
    return this.http.post<string>(`${this.schoolUrl}/slots/${slotId}/reserve`, { topic });
  }

  getReservations(): Observable<SchoolReservation[]> {
    return this.http.get<SchoolReservation[]>(`${this.schoolUrl}/reservations`);
  }

  cancelReservation(reservationId: string): Observable<void> {
    return this.http.delete<void>(`${this.schoolUrl}/reservations/${reservationId}`);
  }

  reviewSession(reservationId: string, rating: number, comment: string | null): Observable<void> {
    return this.http.post<void>(`${this.schoolUrl}/reservations/${reservationId}/review`, { rating, comment });
  }
}
