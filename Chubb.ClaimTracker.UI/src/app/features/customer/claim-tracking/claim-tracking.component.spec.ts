/// <reference types="jasmine" />

import {
  ComponentFixture,
  TestBed,
  fakeAsync,
  tick
} from '@angular/core/testing';

import { NoopAnimationsModule } from
  '@angular/platform-browser/animations';

import { of, throwError } from 'rxjs';

import { ClaimTrackingComponent } from
  './claim-tracking.component';

import { CustomerClaimService } from
  '../../../core/services/customer-claim.service';

import { CustomerClaimResponse } from
  '../../../shared/models/customer-claim-response.model';

import { ClaimStatus } from
  '../../../shared/enums/claim-status.enum';

describe('ClaimTrackingComponent', () => {

  let component: ClaimTrackingComponent;

  let fixture: ComponentFixture<ClaimTrackingComponent>;

  let claimService: jasmine.SpyObj<CustomerClaimService>;

  const mockClaim: CustomerClaimResponse = {
    claimId: 'CLM-1001',
    status: ClaimStatus.Approved,
    statusTitle: 'Claim Approved',
    statusDescription: 'Your claim has been approved.',
    nextAction: 'Please wait for settlement or repair arrangements.',
    createdAt: '2026-12-01T09:00:00Z',
    updatedAt: '2026-12-06T10:00:00Z'
  };

  beforeEach(async () => {

    claimService =
      jasmine.createSpyObj<CustomerClaimService>(
        'CustomerClaimService',
        ['getCustomerClaim']
      );

    claimService.getCustomerClaim.and.returnValue(
      of({ ...mockClaim })
    );

    await TestBed.configureTestingModule({

      imports: [
        ClaimTrackingComponent,
        NoopAnimationsModule
      ],

      providers: [
        {
          provide: CustomerClaimService,
          useValue: claimService
        }
      ]

    }).compileComponents();

    fixture = TestBed.createComponent(
      ClaimTrackingComponent
    );

    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  // TEST 1: Component creation

  it('should create the customer tracking component', () => {

    expect(component).toBeTruthy();
  });

  // TEST 2: Search claim successfully

  it('should retrieve customer claim details', fakeAsync(() => {

    component.claimIdControl.setValue(' clm-1001 ');

    component.trackClaim();

    tick(0);

    expect(claimService.getCustomerClaim)
      .toHaveBeenCalledWith('CLM-1001');

    expect(component.claim?.claimId)
      .toBe('CLM-1001');

    expect(component.claim?.status)
      .toBe(ClaimStatus.Approved);

    expect(component.claim?.statusTitle)
      .toBe('Claim Approved');

    expect(component.lastCheckedAt)
      .not.toBeNull();

    expect(component.isLoading).toBeFalse();

    expect(component.isAutoRefreshActive).toBeTrue();

    fixture.destroy();
  }));

  // TEST 3: Empty claim reference validation

  it('should not call API when claim ID is empty', fakeAsync(() => {

    component.claimIdControl.setValue('');

    component.trackClaim();

    tick(0);

    expect(component.claimIdControl.touched)
      .toBeTrue();

    expect(claimService.getCustomerClaim)
      .not.toHaveBeenCalled();

    fixture.destroy();
  }));

  // TEST 4: Claim not found

  it('should display an error when claim is not found', fakeAsync(() => {

    claimService.getCustomerClaim.and.returnValue(
      throwError(() => ({
        status: 404,
        message: 'Claim not found.'
      }))
    );

    component.claimIdControl.setValue('CLM-9999');

    component.trackClaim();

    tick(0);

    expect(component.claim).toBeNull();

    expect(component.errorMessage)
      .toBe(
        'Claim not found. Please check your claim reference number.'
      );

    expect(component.isLoading).toBeFalse();

    fixture.destroy();
  }));

  // TEST 5: Automatic polling after 30 seconds

  it('should automatically refresh claim after 30 seconds', fakeAsync(() => {

    component.claimIdControl.setValue('CLM-1001');

    component.trackClaim();

    tick(0);

    expect(claimService.getCustomerClaim)
      .toHaveBeenCalledTimes(1);

    const updatedClaim: CustomerClaimResponse = {
      ...mockClaim,
      status: ClaimStatus.RepairInProgress,
      statusTitle: 'Repair in Progress'
    };

    claimService.getCustomerClaim.and.returnValue(
      of(updatedClaim)
    );

    tick(30000);

    expect(claimService.getCustomerClaim)
      .toHaveBeenCalledTimes(2);

    expect(component.claim?.status)
      .toBe(ClaimStatus.RepairInProgress);

    expect(component.claim?.statusTitle)
      .toBe('Repair in Progress');

    fixture.destroy();
  }));

  // TEST 6: Preserve previous data during network failure

  it('should retain last known claim when refresh fails', fakeAsync(() => {

    component.claimIdControl.setValue('CLM-1001');

    component.trackClaim();

    tick(0);

    const previousClaim = component.claim;

    const previousCheckedAt = component.lastCheckedAt;

    claimService.getCustomerClaim.and.returnValue(
      throwError(() => ({
        status: 503,
        message: 'Service unavailable.'
      }))
    );

    component.refreshClaim();

    tick(0);

    expect(component.claim).toEqual(previousClaim);

    expect(component.lastCheckedAt)
      .toEqual(previousCheckedAt);

    expect(component.refreshErrorMessage)
      .toBe(
        'Unable to refresh your claim. ' +
        'Showing the last known status.'
      );

    expect(component.isRefreshing).toBeFalse();

    fixture.destroy();
  }));

  // TEST 7: Stop polling when claim reaches terminal status

  it('should stop automatic polling when claim is settled', fakeAsync(() => {

    const settledClaim: CustomerClaimResponse = {
      ...mockClaim,
      status: ClaimStatus.Settled,
      statusTitle: 'Claim Settled',
      statusDescription: 'Payment has been made.',
      nextAction: 'No further action is required.'
    };

    claimService.getCustomerClaim.and.returnValue(
      of(settledClaim)
    );

    component.claimIdControl.setValue('CLM-1001');

    component.trackClaim();

    tick(0);

    expect(component.claim?.status)
      .toBe(ClaimStatus.Settled);

    expect(component.isAutoRefreshActive)
      .toBeFalse();

    tick(60000);

    expect(claimService.getCustomerClaim)
      .toHaveBeenCalledTimes(1);

    fixture.destroy();
  }));

  // TEST 8: Claim progress tracker

  it('should calculate completed, current and upcoming stages', () => {

    component.claim = { ...mockClaim };

    expect(
      component.getProgressState(ClaimStatus.Lodged)
    ).toBe('completed');

    expect(
      component.getProgressState(ClaimStatus.UnderAssessment)
    ).toBe('completed');

    expect(
      component.getProgressState(ClaimStatus.Approved)
    ).toBe('current');

    expect(
      component.getProgressState(ClaimStatus.RepairInProgress)
    ).toBe('upcoming');

    expect(
      component.getProgressState(ClaimStatus.Settled)
    ).toBe('upcoming');
  });
});