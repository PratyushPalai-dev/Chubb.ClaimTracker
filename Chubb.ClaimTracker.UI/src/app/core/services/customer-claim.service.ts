import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import { CustomerClaimResponse } from
  '../../shared/models/customer-claim-response.model';

@Injectable({
  providedIn: 'root'
})
export class CustomerClaimService {

  private readonly apiUrl =
    `${environment.apiBaseUrl}/customer/claims`;

  constructor(private readonly http: HttpClient) { }

  getCustomerClaim(
    claimId: string
  ): Observable<CustomerClaimResponse> {

    return this.http.get<CustomerClaimResponse>(
      `${this.apiUrl}/${encodeURIComponent(claimId)}`
    );
  }
}