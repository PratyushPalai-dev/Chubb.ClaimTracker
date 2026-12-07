/// <reference types="jasmine" />

import { TestBed } from '@angular/core/testing';

import {
  HttpClientTestingModule,
  HttpTestingController
} from '@angular/common/http/testing';

import { ClaimService } from './claim.service';

import { environment } from '../../../environments/environment';

import { ClaimStatus } from
  '../../shared/enums/claim-status.enum';

import { UpdateClaimStatusRequest } from
  '../../shared/models/update-claim-status-request.model';

describe('ClaimService', () => {

  let service: ClaimService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiBaseUrl}/claims`;

  const claimId = 'CLM-1001';

  const mockClaim = {
    claimId: claimId,
    customerName: 'Priya N.',
    status: ClaimStatus.UnderAssessment,
    createdAt: '2026-12-01T09:00:00Z',
    updatedAt: '2026-12-06T10:00:00Z',
    rowVersion: 'AAAAAAAAAAE=',
    allowedNextStatuses: [
      ClaimStatus.AwaitingDocuments,
      ClaimStatus.Approved,
      ClaimStatus.Rejected
    ]
  };

  beforeEach(() => {

    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ClaimService]
    });

    service = TestBed.inject(ClaimService);

    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  // TEST 1: Service creation

  it('should create the service', () => {

    expect(service).toBeTruthy();
  });

  // TEST 2: Retrieve claim details

  it('should retrieve claim details using GET', () => {

    service.getClaim(claimId).subscribe(response => {

      expect(response.claimId).toBe(claimId);

      expect(response.customerName).toBe('Priya N.');

      expect(response.status)
        .toBe(ClaimStatus.UnderAssessment);

      expect(response.allowedNextStatuses)
        .toContain(ClaimStatus.Approved);
    });

    const request = httpMock.expectOne(
      `${apiUrl}/${claimId}`
    );

    expect(request.request.method).toBe('GET');

    request.flush(mockClaim);
  });

  // TEST 3: Claim not found

  it('should return HTTP 404 when claim does not exist', () => {

    service.getClaim('CLM-9999').subscribe({

      next: () => {
        fail('Expected HTTP 404 error');
      },

      error: error => {
        expect(error.status).toBe(404);
      }
    });

    const request = httpMock.expectOne(
      `${apiUrl}/CLM-9999`
    );

    request.flush(
      { detail: 'Claim was not found.' },
      {
        status: 404,
        statusText: 'Not Found'
      }
    );
  });

  // TEST 4: Update claim status with adjuster header

  it('should update claim status using PUT and adjuster header', () => {

    const updateRequest: UpdateClaimStatusRequest = {
      newStatus: ClaimStatus.Approved,
      reason: 'Assessment completed.',
      rowVersion: mockClaim.rowVersion
    };

    const updatedClaim = {
      ...mockClaim,
      status: ClaimStatus.Approved,
      rowVersion: 'AAAAAAAAAAI=',
      allowedNextStatuses: [
        ClaimStatus.RepairInProgress,
        ClaimStatus.Settled
      ]
    };

    service.updateClaimStatus(
      claimId,
      updateRequest,
      'ADJ-001'
    ).subscribe(response => {

      expect(response.status)
        .toBe(ClaimStatus.Approved);

      expect(response.rowVersion)
        .toBe('AAAAAAAAAAI=');
    });

    const request = httpMock.expectOne(
      `${apiUrl}/${claimId}/status`
    );

    expect(request.request.method).toBe('PUT');

    expect(
      request.request.headers.get('X-Adjuster-Id')
    ).toBe('ADJ-001');

    expect(request.request.body).toEqual(updateRequest);

    request.flush(updatedClaim);
  });

  // TEST 5: Concurrency conflict

  it('should return HTTP 409 for a stale RowVersion', () => {

    const updateRequest: UpdateClaimStatusRequest = {
      newStatus: ClaimStatus.Approved,
      reason: 'Assessment completed.',
      rowVersion: 'AAAAAAAAAAE='
    };

    service.updateClaimStatus(
      claimId,
      updateRequest,
      'ADJ-002'
    ).subscribe({

      next: () => {
        fail('Expected HTTP 409 concurrency conflict');
      },

      error: error => {
        expect(error.status).toBe(409);
      }
    });

    const request = httpMock.expectOne(
      `${apiUrl}/${claimId}/status`
    );

    request.flush(
      {
        detail: 'The claim has been modified by another adjuster.'
      },
      {
        status: 409,
        statusText: 'Conflict'
      }
    );
  });

  // TEST 6: Retrieve audit history

  it('should retrieve claim audit history using GET', () => {

    const mockHistory = [
      {
        id: 1,
        fromStatus: ClaimStatus.Lodged,
        toStatus: ClaimStatus.UnderAssessment,
        changedBy: 'ADJ-001',
        changedAt: '2026-12-06T10:00:00Z',
        reason: 'Assessment started.'
      }
    ];

    service.getClaimHistory(claimId).subscribe(response => {

      expect(response.length).toBe(1);

      expect(response[0].changedBy).toBe('ADJ-001');

      expect(response[0].toStatus)
        .toBe(ClaimStatus.UnderAssessment);
    });

    const request = httpMock.expectOne(
      `${apiUrl}/${claimId}/history`
    );

    expect(request.request.method).toBe('GET');

    request.flush(mockHistory);
  });

  // TEST 7: Retrieve notification history

  it('should retrieve notification history using GET', () => {

    const mockNotifications = [
      {
        id: 1,
        claimStatusHistoryId: 1,
        channel: 'Email',
        templateName: 'claim_approved',
        status: 2,
        retryCount: 0,
        createdAt: '2026-12-06T10:00:00Z',
        sentAt: '2026-12-06T10:00:05Z',
        nextRetryAt: null,
        failureReason: null
      }
    ];

    service.getClaimNotifications(claimId)
      .subscribe(response => {

        expect(response.length).toBe(1);

        expect(response[0].channel).toBe('Email');

        expect(response[0].templateName)
          .toBe('claim_approved');

        expect(response[0].retryCount).toBe(0);
      });

    const request = httpMock.expectOne(
      `${apiUrl}/${claimId}/notifications`
    );

    expect(request.request.method).toBe('GET');

    request.flush(mockNotifications);
  });

  // TEST 8: Claim ID URL encoding

  it('should encode special characters in the claim ID', () => {

    const specialClaimId = 'CLM/1001';

    service.getClaim(specialClaimId).subscribe();

    const request = httpMock.expectOne(
      `${apiUrl}/CLM%2F1001`
    );

    expect(request.request.method).toBe('GET');

    request.flush(mockClaim);
  });
});