using Chubb.ClaimTracker.Business.DTOs.Messaging;
using Chubb.ClaimTracker.Business.Interfaces;
using Chubb.ClaimTracker.Business.Options;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Enums;
using Chubb.ClaimTracker.DataAccess.UnitOfWork;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Services
{
    public class NotificationProcessingService
        : INotificationProcessingService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMessagingVendor _messagingVendor;

        private readonly INotificationRetryPolicy _retryPolicy;

        private readonly NotificationProcessingOptions _options;

        private readonly ILogger<NotificationProcessingService>
            _logger;

        public NotificationProcessingService(
            IUnitOfWork unitOfWork,
            IMessagingVendor messagingVendor,
            INotificationRetryPolicy retryPolicy,
            IOptions<NotificationProcessingOptions> options,
            ILogger<NotificationProcessingService> logger)
        {
            _unitOfWork = unitOfWork;
            _messagingVendor = messagingVendor;
            _retryPolicy = retryPolicy;
            _options = options.Value;
            _logger = logger;
        }

        public async Task ProcessPendingNotificationsAsync(
            CancellationToken cancellationToken = default)
        {
            var notifications =
                await _unitOfWork.Notifications
                    .GetPendingNotificationsAsync(
                        DateTime.UtcNow,
                        _options.BatchSize,
                        cancellationToken);

            foreach (var notification in notifications)
            {
                cancellationToken.ThrowIfCancellationRequested();

                await ProcessNotificationAsync(
                    notification,
                    cancellationToken);
            }
        }

        private async Task ProcessNotificationAsync(Notification notification,
     CancellationToken cancellationToken)
        {
            var currentTime = DateTime.UtcNow;

            // Check whether the retry window has expired
            if (notification.FirstAttemptAt.HasValue &&
                !_retryPolicy.CanRetry(
                    notification.FirstAttemptAt.Value,
                    currentTime))
            {
                notification.Status = NotificationStatus.Failed;

                notification.FailureReason =
                    "Retry window expired. Manual reconciliation required.";

                notification.NextRetryAt = null;

                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                return;
            }

            // Validate recipient
            if (string.IsNullOrWhiteSpace(notification.Recipient))
            {
                notification.Status = NotificationStatus.Failed;

                notification.FailureReason =
                    "No valid recipient available.";

                notification.NextRetryAt = null;

                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                return;
            }

            // Prepare messaging vendor request
            MessagingVendorRequest request;

            try
            {
                request = new MessagingVendorRequest
                {
                    Recipient = notification.Recipient,
                    Template = notification.TemplateName,
                    Payload = JsonSerializer.Deserialize<JsonElement>(
                        notification.Payload)
                };
            }
            catch (JsonException)
            {
                MarkAsFailed(
                    notification,
                    "Invalid notification payload.");

                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                return;
            }

            // Persist attempt information before calling vendor
            notification.FirstAttemptAt ??= currentTime;

            notification.LastAttemptAt = currentTime;

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            // Send notification using original idempotency key
            var result = await _messagingVendor.SendAsync(
                request,
                notification.IdempotencyKey,
                cancellationToken);

            if (result.IsSuccess)
            {
                notification.Status = NotificationStatus.Sent;

                notification.VendorMessageId = result.MessageId;

                notification.SentAt = DateTime.UtcNow;

                notification.NextRetryAt = null;

                notification.FailureReason = null;

                _logger.LogInformation(
                    "Notification {NotificationId} accepted for claim {ClaimId}",
                    notification.Id,
                    notification.ClaimId);
            }
            else if (IsTransientFailure(result.StatusCode))
            {
                ScheduleRetry(
                    notification,
                    result.ErrorMessage ?? "Temporary vendor failure.",
                    result.RetryAfter);
            }
            else
            {
                MarkAsFailed(
                    notification,
                    result.ErrorMessage ?? "Permanent vendor failure.");
            }

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);
        }
        private static bool IsTransientFailure(
    HttpStatusCode statusCode)
        {
            return statusCode == HttpStatusCode.TooManyRequests ||
                   statusCode == HttpStatusCode.RequestTimeout ||
                   ((int)statusCode >= 500 &&
                    (int)statusCode <= 599);
        }
        private void ScheduleRetry(Notification notification, string failureReason,
    TimeSpan? retryAfter = null)
        {
            notification.RetryCount++;

            var currentTime = DateTime.UtcNow;

            var delay = _retryPolicy.GetRetryDelay(
                notification.RetryCount,
                retryAfter);

            var firstAttemptAt =
                notification.FirstAttemptAt ?? currentTime;

            // Check deadline before calculating next retry timestamp
            if (!_retryPolicy.CanRetry(firstAttemptAt, currentTime) ||
                delay >= firstAttemptAt.AddHours(
                    _options.MaxRetryWindowHours) - currentTime)
            {
                MarkAsFailed(
                    notification,
                    "Retry window expired. Manual reconciliation required.");

                return;
            }

            var nextRetryAt = currentTime.Add(delay);

            notification.Status = NotificationStatus.Pending;

            notification.NextRetryAt = nextRetryAt;

            notification.FailureReason = failureReason;

            _logger.LogWarning(
                "Notification {NotificationId} for claim {ClaimId} " +
                "scheduled for retry {RetryCount} at {NextRetryAt}",
                notification.Id,
                notification.ClaimId,
                notification.RetryCount,
                notification.NextRetryAt);
        }
        private void MarkAsFailed(Notification notification,
    string failureReason)
        {
            notification.Status = NotificationStatus.Failed;

            notification.FailureReason = failureReason;

            notification.NextRetryAt = null;

            _logger.LogWarning(
                "Notification {NotificationId} for claim {ClaimId} " +
                "marked as failed after {RetryCount} retryable failures",
                notification.Id,
                notification.ClaimId,
                notification.RetryCount);
        }
    }
}
