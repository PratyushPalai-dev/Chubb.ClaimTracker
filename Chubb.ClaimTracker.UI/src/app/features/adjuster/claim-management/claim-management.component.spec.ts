/// <reference types="jasmine" />

import {
  ComponentFixture,
  TestBed
} from '@angular/core/testing';

import { NoopAnimationsModule } from
  '@angular/platform-browser/animations';

import { of, throwError } from 'rxjs';

import { ClaimManagementComponent } from
  './claim-management.component';

import { ClaimService } from
  '../../../core/services/claim.service';

import { ClaimStatus } from
  '../../../shared/enums/claim-status.enum';

import { ClaimResponse } from
  '../../../shared/models/claim-response.model';

describe('ClaimManagementComponent', () => {

  let component: ClaimManagementComponent;

  let fixture: ComponentFixture<ClaimManagementComponent>;

  let claimService: jasmine.SpyObj<ClaimService>;

  const mockClaim: ClaimResponse = {
    claimId: 'CLM-1001',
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

  beforeEach(async () => {

    claimService = jasmine.createSpyObj<ClaimService>(
      'ClaimService',
      [
        'getClaim',
        'updateClaimStatus',
        'getClaimHistory',
        'getClaimNotifications'
      ]
    );

    claimService.getClaim.and.returnValue(
      of({ ...mockClaim })
    );

    claimService.getClaimHistory.and.returnValue(
      of([])
    );

    claimService.getClaimNotifications.and.returnValue(
      of([])
    );

    await TestBed.configureTestingModule({

      imports: [
        ClaimManagementComponent,
        NoopAnimationsModule
      ],

      providers: [
        {
          provide: ClaimService,
          useValue: claimService
        }
      ]

    }).compileComponents();

    fixture = TestBed.createComponent(
      ClaimManagementComponent
    );

    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  // TEST 1: Component creation

  it('should create the adjuster component', () => {

    expect(component).toBeTruthy();
  });

  // TEST 2: Search claim and load history

  it('should search claim and load history and notifications', () => {

    component.claimIdControl.setValue(' clm-1001 ');

    component.searchClaim();

    expect(claimService.getClaim)
      .toHaveBeenCalledWith('CLM-1001');

    expect(component.claim?.claimId)
      .toBe('CLM-1001');

    expect(component.claim?.status)
      .toBe(ClaimStatus.UnderAssessment);

    expect(component.claim?.allowedNextStatuses)
      .toContain(ClaimStatus.Approved);

    expect(claimService.getClaimHistory)
      .toHaveBeenCalledWith('CLM-1001');

    expect(claimService.getClaimNotifications)
      .toHaveBeenCalledWith('CLM-1001');

    expect(component.isLoading).toBeFalse();

    expect(component.isHistoryLoading).toBeFalse();
  });

  // TEST 3: Invalid search input

  it('should not call API when claim ID is empty', () => {

    component.claimIdControl.setValue('');

    component.searchClaim();

    expect(component.claimIdControl.touched)
      .toBeTrue();

    expect(claimService.getClaim)
      .not.toHaveBeenCalled();
  });

  // TEST 4: Successful claim status update

  it('should update claim using the current RowVersion', () => {

    component.claim = { ...mockClaim };

    const updatedClaim: ClaimResponse = {
      ...mockClaim,
      status: ClaimStatus.Approved,
      rowVersion: 'AAAAAAAAAAI=',
      allowedNextStatuses: [
        ClaimStatus.RepairInProgress,
        ClaimStatus.Settled
      ]
    };

    claimService.updateClaimStatus.and.returnValue(
      of(updatedClaim)
    );

    component.updateStatusForm.setValue({
      adjusterId: 'ADJ-001',
      newStatus: ClaimStatus.Approved,
      reason: 'Assessment completed.'
    });

    component.updateClaimStatus();

    expect(claimService.updateClaimStatus)
      .toHaveBeenCalledWith(
        'CLM-1001',
        {
          newStatus: ClaimStatus.Approved,
          reason: 'Assessment completed.',
          rowVersion: mockClaim.rowVersion
        },
        'ADJ-001'
      );

    expect(component.claim?.status)
      .toBe(ClaimStatus.Approved);

    expect(component.claim?.rowVersion)
      .toBe('AAAAAAAAAAI=');

    expect(component.successMessage)
      .toBe('Claim status updated successfully.');

    expect(component.isUpdating).toBeFalse();
  });

  // TEST 5: Invalid status transition

  it('should prevent invalid status transitions', () => {

    component.claim = { ...mockClaim };

    component.updateStatusForm.setValue({
      adjusterId: 'ADJ-001',
      newStatus: ClaimStatus.Settled,
      reason: ''
    });

    component.updateClaimStatus();

    expect(claimService.updateClaimStatus)
      .not.toHaveBeenCalled();

    expect(component.updateErrorMessage)
      .toBe('Please select a valid next status.');
  });

  // TEST 6: Concurrency conflict

  it('should handle HTTP 409 and prevent another update until refreshed', () => {

    component.claim = { ...mockClaim };

    claimService.updateClaimStatus.and.returnValue(
      throwError(() => ({
        status: 409,
        message: 'The claim has been modified by another adjuster.'
      }))
    );

    component.updateStatusForm.setValue({
      adjusterId: 'ADJ-001',
      newStatus: ClaimStatus.Approved,
      reason: 'Assessment completed.'
    });

    component.updateClaimStatus();

    expect(component.hasConflict).toBeTrue();

    expect(component.updateErrorMessage)
      .toBe('The claim has been modified by another adjuster.');

    expect(component.claim?.status)
      .toBe(ClaimStatus.UnderAssessment);

    expect(component.isUpdating).toBeFalse();

    // Another update must be blocked until refresh
    component.updateClaimStatus();

    expect(claimService.updateClaimStatus)
      .toHaveBeenCalledTimes(1);

    // Refresh should clear the conflict
    component.refreshClaim();

    expect(component.hasConflict).toBeFalse();

    expect(claimService.getClaim)
      .toHaveBeenCalledWith('CLM-1001');
  });
});