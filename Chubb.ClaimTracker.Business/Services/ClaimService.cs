using System;
using Chubb.ClaimTracker.Business.DTOs.Requests;
using Chubb.ClaimTracker.Business.DTOs.Responses;
using Chubb.ClaimTracker.Business.Exceptions;
using Chubb.ClaimTracker.Business.Interfaces;
using Chubb.ClaimTracker.Business.Rules;
using Chubb.ClaimTracker.DataAccess.Context;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Enums;
using Chubb.ClaimTracker.DataAccess.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Chubb.ClaimTracker.Business.Factories;

namespace Chubb.ClaimTracker.Business.Services
{
    public class ClaimService : IClaimService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClaimService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClaimResponse> GetClaimAsync(string claimId, CancellationToken cancellationToken = default)
        {
            var claim = await _unitOfWork.Claims
                .GetByIdAsync(claimId, cancellationToken);

            if (claim is null)
            {
                throw new KeyNotFoundException(
                    $"Claim '{claimId}' was not found.");
            }

            return new ClaimResponse
            {
                ClaimId = claim.ClaimId,
                CustomerName = claim.CustomerName,
                Status = claim.Status,
                CreatedAt = DateTime.SpecifyKind(
                      claim.CreatedAt, DateTimeKind.Utc),

                UpdatedAt = DateTime.SpecifyKind(
                               claim.UpdatedAt, DateTimeKind.Utc),
                RowVersion = claim.RowVersion,
                AllowedNextStatuses = ClaimStatusTransitionRules
                    .GetAllowedNextStatuses(claim.Status)
            };
        }

        public async Task<IReadOnlyList<ClaimStatusHistoryResponse>>GetClaimHistoryAsync(string claimId,CancellationToken cancellationToken = default)
        {
            var exists = await _unitOfWork.Claims
                .ExistsAsync(claimId, cancellationToken);

            if (!exists)
            {
                throw new KeyNotFoundException(
                    $"Claim '{claimId}' was not found.");
            }

            var history = await _unitOfWork.ClaimStatusHistory
                .GetByClaimIdAsync(claimId, cancellationToken);

            return history.Select(x => new ClaimStatusHistoryResponse
            {
                Id = x.Id,
                FromStatus = x.FromStatus,
                ToStatus = x.ToStatus,
                ChangedBy = x.ChangedBy,
                ChangedAt = DateTime.SpecifyKind(
                    x.ChangedAt, DateTimeKind.Utc),
                Reason = x.Reason
            }).ToList();
        }

        public async Task<IReadOnlyList<NotificationResponse>>GetClaimNotificationsAsync(
         string claimId,CancellationToken cancellationToken = default)
        {
            var exists = await _unitOfWork.Claims
                .ExistsAsync(claimId, cancellationToken);

            if (!exists)
            {
                throw new KeyNotFoundException(
                    $"Claim '{claimId}' was not found.");
            }

            var notifications = await _unitOfWork.Notifications
                .GetByClaimIdAsync(claimId, cancellationToken);

            return notifications.Select(x => new NotificationResponse
            {
                Id = x.Id,
                ClaimStatusHistoryId = x.ClaimStatusHistoryId,
                Channel = x.Channel,
                TemplateName = x.TemplateName,
                Status = x.Status,
                RetryCount = x.RetryCount,

                CreatedAt = DateTime.SpecifyKind(
                    x.CreatedAt, DateTimeKind.Utc),

                SentAt = x.SentAt.HasValue
                    ? DateTime.SpecifyKind(
                        x.SentAt.Value, DateTimeKind.Utc)
                    : null,

                NextRetryAt = x.NextRetryAt.HasValue
                    ? DateTime.SpecifyKind(
                        x.NextRetryAt.Value, DateTimeKind.Utc)
                    : null,

                FailureReason = x.FailureReason

            }).ToList();
        }

        public async Task<CustomerClaimResponse> GetCustomerClaimAsync(string claimId,
     CancellationToken cancellationToken = default)
        {
            var claim = await _unitOfWork.Claims
                .GetByIdAsync(claimId, cancellationToken);

            if (claim is null)
            {
                throw new KeyNotFoundException(
                    $"Claim '{claimId}' was not found.");
            }

            var (title, description, nextAction) =
                GetCustomerStatusDetails(claim.Status);

            return new CustomerClaimResponse
            {
                ClaimId = claim.ClaimId,
                Status = claim.Status,
                StatusTitle = title,
                StatusDescription = description,
                NextAction = nextAction,

                CreatedAt = DateTime.SpecifyKind(
                    claim.CreatedAt, DateTimeKind.Utc),

                UpdatedAt = DateTime.SpecifyKind(
                    claim.UpdatedAt, DateTimeKind.Utc)
            };
        }

        public async Task<ClaimResponse> UpdateClaimStatusAsync(string claimId,UpdateClaimStatusRequest request,string adjusterId,
          CancellationToken cancellationToken = default)
        {
            // 1. Validate request
            if (request is null)
            {
                throw new BusinessValidationException(
                    "Request is required.");
            }

            // 2. Validate adjuster identity
            if (string.IsNullOrWhiteSpace(adjusterId) ||
                adjusterId.Length > 100)
            {
                throw new BusinessValidationException(
                    "A valid adjuster identity is required.");
            }

            // 3. Validate requested status
            if (!request.NewStatus.HasValue ||
                !Enum.IsDefined(request.NewStatus.Value))
            {
                throw new BusinessValidationException(
                    "A valid claim status is required.");
            }

            // 4. Validate RowVersion
            if (request.RowVersion is null ||
                request.RowVersion.Length != 8)
            {
                throw new BusinessValidationException(
                    "A valid RowVersion is required.");
            }

            // 5. Validate reason length
            if (request.Reason?.Length > 1000)
            {
                throw new BusinessValidationException(
                    "Reason cannot exceed 1000 characters.");
            }

            // 6. Retrieve tracked claim
            var claim = await _unitOfWork.Claims
                .GetByIdForUpdateAsync(
                    claimId, cancellationToken);

            if (claim is null)
            {
                throw new KeyNotFoundException(
                    $"Claim '{claimId}' was not found.");
            }

            // 7. Check stale RowVersion
            if (!claim.RowVersion.SequenceEqual(request.RowVersion))
            {
                throw new ClaimConcurrencyException(
                    "The claim has been modified by another adjuster. " +
                    "Please refresh and try again.");
            }

            // 8. Set original RowVersion for EF Core
            _unitOfWork.Claims.SetOriginalRowVersion(
                claim, request.RowVersion);
            // 9. Extract current and requested status
            var currentStatus = claim.Status;
            var newStatus = request.NewStatus.Value;
            var reason = request.Reason?.Trim();

            // 10. Validate status transition
            if (!ClaimStatusTransitionRules.IsValidTransition(
                    currentStatus, newStatus))
            {
                throw new BusinessValidationException(
                    $"Status transition from {currentStatus} " +
                    $"to {newStatus} is not allowed.");
            }

            // 11. Validate rejection reason
            if (!ClaimStatusTransitionRules.IsRejectionReasonValid(
                    newStatus, reason))
            {
                throw new BusinessValidationException(
                    "A reason is required when rejecting a claim.");
            }

            // 12. Validate required document details
            if (newStatus == ClaimStatus.AwaitingDocuments &&
                string.IsNullOrWhiteSpace(reason))
            {
                throw new BusinessValidationException(
                    "Please specify which documents are required.");
            }
            // 13. Capture current UTC time
            var currentUtcTime = DateTime.UtcNow;

            // 14. Update claim entity
            claim.Status = newStatus;
            claim.UpdatedAt = currentUtcTime;

            // 15. Create audit history
            var history = new ClaimStatusHistory
            {
                ClaimId = claim.ClaimId,
                FromStatus = currentStatus,
                ToStatus = newStatus,
                ChangedBy = adjusterId.Trim(),
                ChangedAt = currentUtcTime,
                Reason = reason
            };

            // 16. Add audit history
            _unitOfWork.ClaimStatusHistory.Add(history);

            // 17. Create notification outbox records
            var notifications = NotificationOutboxFactory.Create(
                claim, history);

            // 18. Add notification records
            foreach (var notification in notifications)
            {
                _unitOfWork.Notifications.Add(notification);
            }

            // 19. Save all changes atomically
            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new ClaimConcurrencyException(
                    "The claim has been modified by another adjuster. " +
                    "Please refresh and try again.", ex);
            }

            // 20. Return updated claim response
            return new ClaimResponse
            {
                ClaimId = claim.ClaimId,
                CustomerName = claim.CustomerName,
                Status = claim.Status,

                CreatedAt = DateTime.SpecifyKind(
                    claim.CreatedAt, DateTimeKind.Utc),

                UpdatedAt = DateTime.SpecifyKind(
                    claim.UpdatedAt, DateTimeKind.Utc),

                RowVersion = claim.RowVersion,

                AllowedNextStatuses = ClaimStatusTransitionRules
                    .GetAllowedNextStatuses(claim.Status)
            };

        }
        private static (string Title,string Description,string NextAction)GetCustomerStatusDetails(ClaimStatus status)
        {
            return status switch
            {
                ClaimStatus.Lodged => (
                    "Claim Received",
                    "We have received your claim.",
                    "Please wait while we assign an adjuster."),

                ClaimStatus.UnderAssessment => (
                    "Claim Under Review",
                    "An adjuster is reviewing your claim.",
                    "No action is required at this time."),

                ClaimStatus.AwaitingDocuments => (
                    "Additional Documents Required",
                    "We need more information to assess your claim.",
                    "Please provide the requested documents."),

                ClaimStatus.Approved => (
                    "Claim Approved",
                    "Your claim has been approved.",
                    "Please wait for settlement or repair arrangements."),

                ClaimStatus.RepairInProgress => (
                    "Repair in Progress",
                    "Our repair partner is carrying out the repair work.",
                    "Please wait for the repair to be completed."),

                ClaimStatus.Settled => (
                    "Claim Settled",
                    "Payment has been made for your claim.",
                    "No further action is required."),

                ClaimStatus.Rejected => (
                    "Claim Declined",
                    "Your claim has not been approved.",
                    "Please refer to the rejection notice or contact support."),

                _ => (
                    "Status Unavailable",
                    "Your claim status is currently unavailable.",
                    "Please contact customer support.")
            };
        }
    }
}