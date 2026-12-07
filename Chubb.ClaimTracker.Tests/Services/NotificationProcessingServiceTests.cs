using Chubb.ClaimTracker.Business.DTOs.Messaging;
using Chubb.ClaimTracker.Business.Interfaces;
using Chubb.ClaimTracker.Business.Options;
using Chubb.ClaimTracker.Business.Services;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Enums;
using Chubb.ClaimTracker.DataAccess.Interfaces;
using Chubb.ClaimTracker.DataAccess.UnitOfWork;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Tests.Services
{
    public class NotificationProcessingServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<INotificationRepository> _notificationRepositoryMock;
        private readonly Mock<IMessagingVendor> _messagingVendorMock;

        private readonly NotificationProcessingService _service;

        public NotificationProcessingServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _notificationRepositoryMock =
                new Mock<INotificationRepository>();

            _messagingVendorMock =
                new Mock<IMessagingVendor>();

            _unitOfWorkMock
                .SetupGet(x => x.Notifications)
                .Returns(_notificationRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var options = Options.Create(
                new NotificationProcessingOptions
                {
                    BatchSize = 10,
                    PollingIntervalSeconds = 5,
                    InitialRetryDelaySeconds = 5,
                    MaxRetryDelaySeconds = 300,
                    MaxRetryWindowHours = 23
                });

            var retryPolicy = new NotificationRetryPolicy(options);

            _service = new NotificationProcessingService(
                _unitOfWorkMock.Object,
                _messagingVendorMock.Object,
                retryPolicy,
                options,
                NullLogger<NotificationProcessingService>.Instance);
        }

        private static Notification CreateNotification()
        {
            return new Notification
            {
                Id = 1,
                ClaimId = "CLM-1001",
                Recipient = "priya@example.com",
                Channel = "Email",
                TemplateName = "claim_approved",
                Payload = "{\"claimId\":\"CLM-1001\"}",
                Status = NotificationStatus.Pending,
                IdempotencyKey = Guid.NewGuid().ToString(),
                RetryCount = 0,
                CreatedAt = DateTime.UtcNow,
                NextRetryAt = DateTime.UtcNow
            };
        }

        private void SetupPendingNotifications(
            params Notification[] notifications)
        {
            _notificationRepositoryMock
                .Setup(x => x.GetPendingNotificationsAsync(
                    It.IsAny<DateTime>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(
                    (IReadOnlyList<Notification>)notifications);
        }

        private void SetupVendorResponse(
            MessagingVendorResult result)
        {
            _messagingVendorMock
                .Setup(x => x.SendAsync(
                    It.IsAny<MessagingVendorRequest>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(result);
        }

        private void VerifyVendorNotCalled()
        {
            _messagingVendorMock.Verify(
                x => x.SendAsync(
                    It.IsAny<MessagingVendorRequest>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        // TEST 1: Vendor accepts notification

        [Fact]
        public async Task ProcessPendingNotificationsAsync_VendorAccepted_MarksAsSent()
        {
            // Arrange
            var notification = CreateNotification();

            SetupPendingNotifications(notification);

            SetupVendorResponse(new MessagingVendorResult
            {
                StatusCode = HttpStatusCode.Accepted,
                MessageId = "MSG-1001"
            });

            // Act
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            Assert.Equal(
                NotificationStatus.Sent,
                notification.Status);

            Assert.Equal(
                "MSG-1001",
                notification.VendorMessageId);

            Assert.NotNull(notification.SentAt);
            Assert.NotNull(notification.FirstAttemptAt);
            Assert.NotNull(notification.LastAttemptAt);

            Assert.Null(notification.NextRetryAt);
            Assert.Null(notification.FailureReason);

            Assert.Equal(0, notification.RetryCount);

            _unitOfWorkMock.Verify(
                x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Exactly(2));
        }

        // TEST 2: Vendor returns HTTP 503

        [Fact]
        public async Task ProcessPendingNotificationsAsync_Vendor503_SchedulesRetry()
        {
            // Arrange
            var notification = CreateNotification();

            SetupPendingNotifications(notification);

            SetupVendorResponse(new MessagingVendorResult
            {
                StatusCode = HttpStatusCode.ServiceUnavailable,
                ErrorMessage = "Vendor returned HTTP 503."
            });

            var startedAt = DateTime.UtcNow;

            // Act
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            Assert.Equal(
                NotificationStatus.Pending,
                notification.Status);

            Assert.Equal(1, notification.RetryCount);

            Assert.NotNull(notification.NextRetryAt);

            Assert.True(
                notification.NextRetryAt.Value >=
                startedAt.AddSeconds(5));

            Assert.Null(notification.SentAt);

            Assert.Equal(
                "Vendor returned HTTP 503.",
                notification.FailureReason);
        }

        // TEST 3: Vendor returns HTTP 429 with Retry-After

        [Fact]
        public async Task ProcessPendingNotificationsAsync_Vendor429_RespectsRetryAfter()
        {
            // Arrange
            var notification = CreateNotification();

            SetupPendingNotifications(notification);

            SetupVendorResponse(new MessagingVendorResult
            {
                StatusCode = HttpStatusCode.TooManyRequests,
                RetryAfter = TimeSpan.FromSeconds(30),
                ErrorMessage = "Vendor rate limit exceeded."
            });

            var startedAt = DateTime.UtcNow;

            // Act
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            Assert.Equal(
                NotificationStatus.Pending,
                notification.Status);

            Assert.Equal(1, notification.RetryCount);

            Assert.NotNull(notification.NextRetryAt);

            Assert.True(
                notification.NextRetryAt.Value >=
                startedAt.AddSeconds(30));

            Assert.Null(notification.SentAt);
        }

        // TEST 4: Permanent vendor failure

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        public async Task ProcessPendingNotificationsAsync_PermanentFailure_MarksAsFailed(
            HttpStatusCode statusCode)
        {
            // Arrange
            var notification = CreateNotification();

            SetupPendingNotifications(notification);

            SetupVendorResponse(new MessagingVendorResult
            {
                StatusCode = statusCode,
                ErrorMessage = "Permanent vendor failure."
            });

            // Act
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            Assert.Equal(
                NotificationStatus.Failed,
                notification.Status);

            Assert.Null(notification.NextRetryAt);
            Assert.Null(notification.SentAt);

            Assert.Equal(0, notification.RetryCount);

            Assert.Equal(
                "Permanent vendor failure.",
                notification.FailureReason);
        }

        // TEST 5: Retry window expired

        [Fact]
        public async Task ProcessPendingNotificationsAsync_RetryWindowExpired_MarksAsFailed()
        {
            // Arrange
            var notification = CreateNotification();

            notification.FirstAttemptAt =
                DateTime.UtcNow.AddHours(-24);

            notification.RetryCount = 10;

            SetupPendingNotifications(notification);

            // Act
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            Assert.Equal(
                NotificationStatus.Failed,
                notification.Status);

            Assert.Null(notification.NextRetryAt);

            Assert.Contains(
                "Retry window expired",
                notification.FailureReason!);

            VerifyVendorNotCalled();
        }

        // TEST 6: Invalid recipient

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ProcessPendingNotificationsAsync_InvalidRecipient_MarksAsFailed(
            string? recipient)
        {
            // Arrange
            var notification = CreateNotification();

            notification.Recipient = recipient;

            SetupPendingNotifications(notification);

            // Act
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            Assert.Equal(
                NotificationStatus.Failed,
                notification.Status);

            Assert.Equal(
                "No valid recipient available.",
                notification.FailureReason);

            Assert.Null(notification.NextRetryAt);

            VerifyVendorNotCalled();
        }

        // TEST 7: Invalid JSON payload

        [Fact]
        public async Task ProcessPendingNotificationsAsync_InvalidPayload_MarksAsFailed()
        {
            // Arrange
            var notification = CreateNotification();

            notification.Payload = "invalid-json";

            SetupPendingNotifications(notification);

            // Act
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            Assert.Equal(
                NotificationStatus.Failed,
                notification.Status);

            Assert.Equal(
                "Invalid notification payload.",
                notification.FailureReason);

            Assert.Null(notification.NextRetryAt);

            VerifyVendorNotCalled();
        }

        // TEST 8: Vendor failure followed by recovery.
        // Both attempts must use the same idempotency key.

        [Fact]
        public async Task ProcessPendingNotificationsAsync_Retry_UsesSameIdempotencyKey()
        {
            // Arrange
            var notification = CreateNotification();

            var originalKey = notification.IdempotencyKey;

            SetupPendingNotifications(notification);

            _messagingVendorMock
                .SetupSequence(x => x.SendAsync(
                    It.IsAny<MessagingVendorRequest>(),
                    originalKey,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new MessagingVendorResult
                {
                    StatusCode =
                        HttpStatusCode.ServiceUnavailable,

                    ErrorMessage = "Temporary failure."
                })
                .ReturnsAsync(new MessagingVendorResult
                {
                    StatusCode = HttpStatusCode.Accepted,
                    MessageId = "MSG-1002"
                });

            // Act: First attempt
            await _service.ProcessPendingNotificationsAsync();

            Assert.Equal(
                NotificationStatus.Pending,
                notification.Status);

            Assert.Equal(1, notification.RetryCount);

            var firstAttemptAt = notification.FirstAttemptAt;

            // Simulate the retry becoming due
            notification.NextRetryAt =
                DateTime.UtcNow.AddSeconds(-1);

            // Act: Second attempt
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            Assert.Equal(
                NotificationStatus.Sent,
                notification.Status);

            Assert.Equal(
                originalKey,
                notification.IdempotencyKey);

            Assert.Equal(
                firstAttemptAt,
                notification.FirstAttemptAt);

            Assert.Equal(
                "MSG-1002",
                notification.VendorMessageId);

            Assert.Equal(1, notification.RetryCount);

            Assert.Null(notification.NextRetryAt);
            Assert.Null(notification.FailureReason);

            _messagingVendorMock.Verify(
                x => x.SendAsync(
                    It.IsAny<MessagingVendorRequest>(),
                    originalKey,
                    It.IsAny<CancellationToken>()),
                Times.Exactly(2));
        }

        // TEST 9: Retry delay exceeds remaining retry window

        [Fact]
        public async Task ProcessPendingNotificationsAsync_RetryDelayExceedsDeadline_MarksAsFailed()
        {
            // Arrange
            var notification = CreateNotification();

            notification.FirstAttemptAt =
                DateTime.UtcNow
                    .AddHours(-23)
                    .AddSeconds(30);

            SetupPendingNotifications(notification);

            SetupVendorResponse(new MessagingVendorResult
            {
                StatusCode = HttpStatusCode.TooManyRequests,
                RetryAfter = TimeSpan.FromSeconds(60)
            });

            // Act
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            Assert.Equal(
                NotificationStatus.Failed,
                notification.Status);

            Assert.Null(notification.NextRetryAt);

            Assert.Contains(
                "Retry window expired",
                notification.FailureReason!);
        }

        // TEST 10: No pending notifications

        [Fact]
        public async Task ProcessPendingNotificationsAsync_NoPendingNotifications_DoesNotCallVendor()
        {
            // Arrange
            SetupPendingNotifications();

            // Act
            await _service.ProcessPendingNotificationsAsync();

            // Assert
            VerifyVendorNotCalled();

            _unitOfWorkMock.Verify(
                x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
