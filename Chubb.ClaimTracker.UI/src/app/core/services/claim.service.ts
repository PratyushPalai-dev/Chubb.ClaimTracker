import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { ClaimResponse } from
  '../../shared/models/claim-response.model';

import { UpdateClaimStatusRequest } from
  '../../shared/models/update-claim-status-request.model';

import { ClaimStatusHistoryResponse } from
  '../../shared/models/claim-status-history-response.model';

import { NotificationResponse } from
  '../../shared/models/notification-response.model';

@Injectable({
  providedIn: 'root'
})
export class ClaimService {

  private readonly apiUrl = `${environment.apiBaseUrl}/claims`;

  constructor(private readonly http: HttpClient) { }

  // Get claim details
  getClaim(claimId: string): Observable<ClaimResponse> {

    return this.http.get<ClaimResponse>(
      `${this.apiUrl}/${encodeURIComponent(claimId)}`
    );
  }

  // Update claim status
  updateClaimStatus(
    claimId: string,
    request: UpdateClaimStatusRequest,
    adjusterId: string
  ): Observable<ClaimResponse> {

    const headers = new HttpHeaders({
      'X-Adjuster-Id': adjusterId
    });

    return this.http.put<ClaimResponse>(
      `${this.apiUrl}/${encodeURIComponent(claimId)}/status`,
      request,
      { headers }
    );
  }

  // Get claim audit history
  getClaimHistory(
    claimId: string
  ): Observable<ClaimStatusHistoryResponse[]> {

    return this.http.get<ClaimStatusHistoryResponse[]>(
      `${this.apiUrl}/${encodeURIComponent(claimId)}/history`
    );
  }

  // Get notification history
  getClaimNotifications(
    claimId: string
  ): Observable<NotificationResponse[]> {

    return this.http.get<NotificationResponse[]>(
      `${this.apiUrl}/${encodeURIComponent(claimId)}/notifications`
    );
  }
}