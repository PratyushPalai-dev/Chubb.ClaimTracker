import { CommonModule } from '@angular/common';
import {
  Component,
  DestroyRef,
  inject,
  OnInit
} from '@angular/core';

import {
  FormControl,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  finalize, Subject, timer, merge, EMPTY, switchMap,
  exhaustMap,
  catchError,
  tap,
  timeout,
  takeWhile,
  throwError
} from 'rxjs';

import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { ClaimService } from
  '../../../core/services/claim.service';

import { CustomerClaimResponse } from
  '../../../shared/models/customer-claim-response.model';

import { ClaimStatus } from
  '../../../shared/enums/claim-status.enum';
import { CustomerClaimService } from '../../../core/services/customer-claim.service';

@Component({
  selector: 'app-claim-tracking',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './claim-tracking.component.html',
  styleUrl: './claim-tracking.component.css'
})
export class ClaimTrackingComponent implements OnInit {

  private readonly claimService = inject(CustomerClaimService);

  private readonly destroyRef = inject(DestroyRef);

  readonly claimStatus = ClaimStatus;

  claim: CustomerClaimResponse | null = null;

  isLoading = false;

  errorMessage = '';

  lastCheckedAt: Date | null = null;

  readonly claimIdControl = new FormControl('', {
    nonNullable: true,
    validators: [
      Validators.required,
      Validators.maxLength(20)
    ]
  });
  readonly progressSteps = [
    {
      status: ClaimStatus.Lodged,
      title: 'Claim Received',
      description: 'Your claim has been registered.'
    },
    {
      status: ClaimStatus.UnderAssessment,
      title: 'Claim Assessment',
      description: 'Your claim is reviewed by our team.'
    },
    {
      status: ClaimStatus.Approved,
      title: 'Claim Approved',
      description: 'Your claim has been approved.'
    },
    {
      status: ClaimStatus.RepairInProgress,
      title: 'Repair in Progress',
      description: 'Repair work may be carried out if required.'
    },
    {
      status: ClaimStatus.Settled,
      title: 'Settlement',
      description: 'Your claim settlement is completed.'
    }
  ];
  private readonly trackClaimSubject = new Subject<string>();

  private readonly refreshSubject = new Subject<void>();

  private readonly pollingInterval = 30000;

  private readonly requestTimeout = 15000;

  isRefreshing = false;

  isAutoRefreshActive = false;

  refreshErrorMessage = '';
  ngOnInit(): void {
    this.initializeClaimTracking();
  }
  trackClaim(): void {

    const claimId = this.claimIdControl.value
      .trim()
      .toUpperCase();

    this.claimIdControl.setValue(claimId);

    if (this.claimIdControl.invalid) {

      this.claimIdControl.markAsTouched();

      return;

    }

    this.trackClaimSubject.next(claimId);

  }
  getCustomerStatusClass(status: ClaimStatus): string {

    switch (status) {

      case ClaimStatus.Lodged:
        return 'customer-lodged';

      case ClaimStatus.UnderAssessment:
        return 'customer-assessment';

      case ClaimStatus.AwaitingDocuments:
        return 'customer-awaiting';

      case ClaimStatus.Approved:
        return 'customer-approved';

      case ClaimStatus.RepairInProgress:
        return 'customer-repair';

      case ClaimStatus.Settled:
        return 'customer-settled';

      case ClaimStatus.Rejected:
        return 'customer-rejected';

      default:
        return 'customer-lodged';

    }
  }
  getCustomerStatusIcon(status: ClaimStatus): string {

    switch (status) {

      case ClaimStatus.Lodged:
        return 'assignment';

      case ClaimStatus.UnderAssessment:
        return 'manage_search';

      case ClaimStatus.AwaitingDocuments:
        return 'description';

      case ClaimStatus.Approved:
        return 'check_circle';

      case ClaimStatus.RepairInProgress:
        return 'build';

      case ClaimStatus.Settled:
        return 'task_alt';

      case ClaimStatus.Rejected:
        return 'cancel';

      default:
        return 'info_outline';

    }
  }
  refreshClaim(): void {

    if (
      !this.claim ||
      this.isLoading ||
      this.isRefreshing
    ) {
      return;
    }

    if (this.isTerminalStatus(this.claim.status)) {

      this.trackClaimSubject.next(this.claim.claimId);

      return;

    }

    this.refreshSubject.next();

  }
  getProgressState(
    stepStatus: ClaimStatus
  ): 'completed' | 'current' | 'upcoming' | 'optional' {

    if (!this.claim) {
      return 'upcoming';
    }

    const currentStatus = this.claim.status;

    if (stepStatus === currentStatus) {
      return 'current';
    }

    if (currentStatus === ClaimStatus.AwaitingDocuments) {

      return stepStatus === ClaimStatus.Lodged
        ? 'completed'
        : stepStatus === ClaimStatus.UnderAssessment
          ? 'current'
          : 'upcoming';
    }

    if (
      currentStatus === ClaimStatus.Settled &&
      stepStatus === ClaimStatus.RepairInProgress
    ) {
      return 'optional';
    }

    const currentIndex = this.progressSteps.findIndex(
      step => step.status === currentStatus
    );

    const stepIndex = this.progressSteps.findIndex(
      step => step.status === stepStatus
    );

    return stepIndex < currentIndex
      ? 'completed'
      : 'upcoming';
  }
  getProgressIcon(status: ClaimStatus): string {

    switch (this.getProgressState(status)) {

      case 'completed':
        return 'check_circle';

      case 'current':
        return 'radio_button_checked';

      case 'optional':
        return 'remove_circle_outline';

      default:
        return 'radio_button_unchecked';
    }
  }
  private initializeClaimTracking(): void {

    this.trackClaimSubject.pipe(

      switchMap(claimId => {

        this.claim = null;
        this.errorMessage = '';
        this.refreshErrorMessage = '';
        this.lastCheckedAt = null;
        this.isAutoRefreshActive = true;

        return merge(

          timer(0, this.pollingInterval),

          this.refreshSubject

        ).pipe(

          exhaustMap(() => {

            const isInitialRequest = !this.claim;

            this.isLoading = isInitialRequest;
            this.isRefreshing = !isInitialRequest;

            return this.claimService
              .getCustomerClaim(claimId)
              .pipe(

                timeout(this.requestTimeout),

                tap(response => {

                  this.claim = response;
                  this.lastCheckedAt = new Date();

                  this.errorMessage = '';
                  this.refreshErrorMessage = '';

                }),

                catchError(error => {
                  if (error.status === 404 && !this.claim) {

                    this.errorMessage =
                      'Claim not found. Please check your claim reference number.';

                    return throwError(() => error);

                  }
                  if (this.claim) {

                    this.refreshErrorMessage =
                      'Unable to refresh your claim. ' +
                      'Showing the last known status.';

                  } else {

                    this.errorMessage =
                      error.status === 404
                        ? 'Claim not found. Please check your claim reference number.'
                        : 'Unable to retrieve your claim. Please try again.';

                  }

                  return EMPTY;

                }),
                catchError(() => EMPTY),

                finalize(() => {

                  this.isLoading = false;
                  this.isRefreshing = false;

                })

              );

          }),

          takeWhile(response => {

            return !this.isTerminalStatus(response.status);

          }, true),

          finalize(() => {

            this.isAutoRefreshActive = false;

          })

        );

      }),

      takeUntilDestroyed(this.destroyRef)

    ).subscribe();

  }
  private isTerminalStatus(status: ClaimStatus): boolean {

    return status === ClaimStatus.Settled ||
      status === ClaimStatus.Rejected;

  }
}