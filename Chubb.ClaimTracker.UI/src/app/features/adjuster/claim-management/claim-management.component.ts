import { Component, DestroyRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';

import {
  FormControl,
  ReactiveFormsModule,
  Validators,
  FormGroup
} from '@angular/forms';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ClaimStatus } from
  '../../../shared/enums/claim-status.enum';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ClaimService } from
  '../../../core/services/claim.service';

import { ClaimResponse } from
  '../../../shared/models/claim-response.model';

import { ClaimStatusLabels } from
  '../../../shared/enums/claim-status.enum';
import { MatSelectModule } from '@angular/material/select';

import { UpdateClaimStatusRequest } from
  '../../../shared/models/update-claim-status-request.model';
import { forkJoin, finalize } from 'rxjs';

import { ClaimStatusHistoryResponse } from
  '../../../shared/models/claim-status-history-response.model';

import { NotificationResponse } from
  '../../../shared/models/notification-response.model';

import {
  NotificationStatus,
  NotificationStatusLabels
} from '../../../shared/enums/notification-status.enum';

@Component({
  selector: 'app-claim-management',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatSelectModule
  ],
  templateUrl: './claim-management.component.html',
  styleUrl: './claim-management.component.css'
})
export class ClaimManagementComponent {

  private readonly claimService = inject(ClaimService);
  private readonly destroyRef = inject(DestroyRef);

  readonly claimStatusLabels = ClaimStatusLabels;

  readonly claimIdControl = new FormControl('', {
    nonNullable: true,
    validators: [
      Validators.required,
      Validators.maxLength(20)
    ]
  });

  claim: ClaimResponse | null = null;

  isLoading = false;

  errorMessage = '';
  isUpdating = false;

  successMessage = '';

  updateErrorMessage = '';

  hasConflict = false;

  readonly claimStatus = ClaimStatus;

  readonly updateStatusForm = new FormGroup({

    adjusterId: new FormControl('ADJ-001', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.maxLength(100)
      ]
    }),

    newStatus: new FormControl<ClaimStatus | null>(
      null,
      Validators.required
    ),

    reason: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.maxLength(1000)
      ]
    })

  });
  claimHistory: ClaimStatusHistoryResponse[] = [];

  notifications: NotificationResponse[] = [];

  isHistoryLoading = false;

  historyErrorMessage = '';

  readonly notificationStatusLabels =
    NotificationStatusLabels;

  readonly notificationStatus = NotificationStatus;
  getStatusClass(status: ClaimStatus): string {

    switch (status) {

      case ClaimStatus.Lodged:
        return 'status-lodged';

      case ClaimStatus.UnderAssessment:
        return 'status-assessment';

      case ClaimStatus.AwaitingDocuments:
        return 'status-awaiting';

      case ClaimStatus.Approved:
        return 'status-approved';

      case ClaimStatus.RepairInProgress:
        return 'status-repair';

      case ClaimStatus.Settled:
        return 'status-settled';

      case ClaimStatus.Rejected:
        return 'status-rejected';

      default:
        return 'status-default';
    }
  }
  onStatusChange(status: ClaimStatus | null): void {

    const reasonControl =
      this.updateStatusForm.controls.reason;

    if (status === ClaimStatus.Rejected) {

      reasonControl.setValidators([
        Validators.required,
        Validators.pattern(/\S/),
        Validators.maxLength(1000)
      ]);

    } else {

      reasonControl.setValidators([
        Validators.maxLength(1000)
      ]);

    }

    reasonControl.updateValueAndValidity();
  }
  resetUpdateForm(): void {
    if (this.hasConflict) {
      return;
    }
    this.updateStatusForm.reset({
      adjusterId:
        this.updateStatusForm.controls.adjusterId.value,
      newStatus: null,
      reason: ''
    });

    this.onStatusChange(null);

    this.updateErrorMessage = '';
  }

  updateClaimStatus(): void {

    if (
      !this.claim ||
      this.isUpdating ||
      this.isLoading ||
      this.hasConflict
    ) {
      return;
    }

    const adjusterControl =
      this.updateStatusForm.controls.adjusterId;

    adjusterControl.setValue(
      adjusterControl.value.trim()
    );

    if (this.updateStatusForm.invalid) {

      this.updateStatusForm.markAllAsTouched();

      return;
    }

    const formValue =
      this.updateStatusForm.getRawValue();

    if (
      formValue.newStatus === null ||
      !this.claim.allowedNextStatuses.includes(
        formValue.newStatus
      )
    ) {

      this.updateErrorMessage =
        'Please select a valid next status.';

      return;
    }

    const request: UpdateClaimStatusRequest = {

      newStatus: formValue.newStatus,

      reason: formValue.reason.trim() || null,

      rowVersion: this.claim.rowVersion

    };

    this.isUpdating = true;

    this.successMessage = '';

    this.updateErrorMessage = '';

    this.updateStatusForm.disable();

    this.claimService
      .updateClaimStatus(
        this.claim.claimId,
        request,
        formValue.adjusterId
      )
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {

          this.isUpdating = false;

          this.updateStatusForm.enable();

        })
      )
      .subscribe({

        next: (response) => {

          this.claim = response;

          this.resetUpdateForm();

          this.successMessage =
            'Claim status updated successfully.';

          this.loadClaimHistoryAndNotifications(
            response.claimId
          );

        },

        error: (error) => {

          this.hasConflict = error.status === 409;

          this.updateErrorMessage =
            error.message ||
            'Unable to update claim status.';

        }

      });

  }

  searchClaim(): void {

    if (
      this.isLoading ||
      this.isUpdating ||
      this.isHistoryLoading
    ) {
      return;
    }

    this.claimIdControl.setValue(
      this.claimIdControl.value.trim().toUpperCase()
    );

    if (this.claimIdControl.invalid) {
      this.claimIdControl.markAsTouched();
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.claim = null;
    this.successMessage = '';
    this.hasConflict = false;
    this.resetUpdateForm();

    this.claimService
      .getClaim(this.claimIdControl.value)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isLoading = false;
        })
      )
      .subscribe({

        next: (response) => {

          this.claim = response;

          this.loadClaimHistoryAndNotifications(
            response.claimId
          );

        },

        error: (error) => {
          this.errorMessage =
            error.message || 'Unable to retrieve claim details.';
        }
      });
  }
  loadClaimHistoryAndNotifications(claimId: string): void {

    this.isHistoryLoading = true;

    this.historyErrorMessage = '';

    this.claimHistory = [];

    this.notifications = [];

    forkJoin({

      history: this.claimService.getClaimHistory(claimId),

      notifications:
        this.claimService.getClaimNotifications(claimId)

    })
      .pipe(
        takeUntilDestroyed(this.destroyRef),

        finalize(() => {
          this.isHistoryLoading = false;
        })
      )
      .subscribe({

        next: (response) => {

          this.claimHistory = response.history;

          this.notifications = response.notifications;

        },

        error: (error) => {

          this.historyErrorMessage =
            error.message ||
            'Unable to retrieve claim history and notifications.';

        }

      });

  }
  getNotificationStatusClass(
    status: NotificationStatus
  ): string {

    switch (status) {

      case NotificationStatus.Pending:
        return 'notification-pending';

      case NotificationStatus.Sent:
        return 'notification-sent';

      case NotificationStatus.Failed:
        return 'notification-failed';

      default:
        return 'status-default';
    }
  }
  getNotificationCount(
    status: NotificationStatus
  ): number {

    return this.notifications.filter(
      notification => notification.status === status
    ).length;
  }
  refreshHistory(): void {

    if (
      !this.claim ||
      this.isHistoryLoading ||
      this.isLoading ||
      this.isUpdating
    ) {
      return;
    }

    this.loadClaimHistoryAndNotifications(
      this.claim.claimId
    );
  }
  getNotificationIcon(channel: string | null): string {

    switch (channel?.toLowerCase()) {

      case 'email':
        return 'email';

      case 'sms':
        return 'sms';

      default:
        return 'warning_amber';
    }
  }
  refreshClaim(): void {

    if (
      !this.claim ||
      this.isLoading ||
      this.isUpdating ||
      this.isHistoryLoading
    ) {
      return;
    }

    this.claimIdControl.setValue(
      this.claim.claimId
    );

    this.searchClaim();
  }
}