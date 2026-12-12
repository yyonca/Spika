import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api';

export interface NeedRequest {
  category: number;
  itemName: string;
  quantity: number;
  ageGroup: string;
  onlyNewOrLightlyUsed: boolean;
  noSmallParts: boolean;
  cleanAndComplete: boolean;
}

export type UpdateNeedRequest = Omit<NeedRequest, 'category' | 'itemName'>;

@Injectable({ providedIn: 'root' })
export class NeedService {
  private http = inject(HttpClient);

  create(schoolId: string, request: NeedRequest): Observable<string> {
    return this.http.post<string>(`${API_URL}/schools/${schoolId}/needs`, request);
  }

  update(schoolId: string, needId: string, request: UpdateNeedRequest): Observable<void> {
    return this.http.put<void>(`${API_URL}/schools/${schoolId}/needs/${needId}`, request);
  }
}
