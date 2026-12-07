using Chubb.ClaimTracker.Business.Factories;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Tests.Factories
{
    public class NotificationOutboxFactoryTests
    {
        private static Claim CreateClaim()
        {
            return new Claim
            {
                ClaimId = "CLM-1001",
                CustomerName = "Priya N.",
                Email = "priya@example.com",
                PhoneNumber = "+12025550101",
                IsEmailOptedIn = true,
                IsSmsOptedIn = true,
                Status = ClaimStatus.Approved,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow,
                RowVersion = new byte[8]
            };
        }

        private static ClaimStatusHistory CreateHistory(
            ClaimStatus toStatus = ClaimStatus.Approved,
            ClaimStatus fromStatus = ClaimStatus.UnderAssessment)
        {
            return new ClaimStatusHistory
            {
                Id = 1,
                ClaimId = "CLM-1001",
                FromStatus = fromStatus,
                ToStatus = toStatus,
                ChangedBy = "ADJ-001",
                ChangedAt = DateTime.UtcNow,
                Reason = "Claim assessment completed."
            };
        }

        // TEST 1: Both Email and SMS opted in

        [Fact]
        public void Create_BothChannelsOptedIn_CreatesTwoNotifications()
        {
            // Arrange
            var claim = CreateClaim();
            var history = CreateHistory();

            // Act
            var result = NotificationOutboxFactory.Create(
                claim, history);

            // Assert
            Assert.Equal(2, result.Count);

            var email = Assert.Single(
                result.Where(x => x.Channel == "Email"));

            var sms = Assert.Single(
                result.Where(x => x.Channel == "SMS"));

            Assert.Equal(claim.Email, email.Recipient);
            Assert.Equal(claim.PhoneNumber, sms.Recipient);

            Assert.All(result, notification =>
            {
                Assert.Equal(
                    NotificationStatus.Pending,
                    notification.Status);

                Assert.Equal(
                    claim.ClaimId,
                    notification.ClaimId);

                Assert.Equal(
                    "claim_approved",
                    notification.TemplateName);

                Assert.Equal(
                    0,
                    notification.RetryCount);

                Assert.Equal(
                    history.ChangedAt,
                    notification.CreatedAt);

                Assert.Equal(
                    history.ChangedAt,
                    notification.NextRetryAt);

                Assert.Same(
                    history,
                    notification.ClaimStatusHistory);

                Assert.False(
                    string.IsNullOrWhiteSpace(
                        notification.IdempotencyKey));

                Assert.False(
                    string.IsNullOrWhiteSpace(
                        notification.Payload));

                Assert.Null(notification.FailureReason);
            });

            // Each channel must have a unique idempotency key
            Assert.NotEqual(
                email.IdempotencyKey,
                sms.IdempotencyKey);
        }

        // TEST 2: Only Email opted in

        [Fact]
        public void Create_OnlyEmailOptedIn_CreatesEmailNotification()
        {
            // Arrange
            var claim = CreateClaim();

            claim.IsSmsOptedIn = false;

            var history = CreateHistory();

            // Act
            var result = NotificationOutboxFactory.Create(
                claim, history);

            // Assert
            var notification = Assert.Single(result);

            Assert.Equal(
                "Email",
                notification.Channel);

            Assert.Equal(
                claim.Email,
                notification.Recipient);

            Assert.Equal(
                NotificationStatus.Pending,
                notification.Status);

            Assert.Equal(
                "claim_approved",
                notification.TemplateName);

            Assert.NotNull(notification.NextRetryAt);
        }

        // TEST 3: No valid customer contact

        [Fact]
        public void Create_NoValidContact_CreatesFailedNotification()
        {
            // Arrange
            var claim = CreateClaim();

            claim.Email = null;
            claim.PhoneNumber = null;

            claim.IsEmailOptedIn = false;
            claim.IsSmsOptedIn = false;

            var history = CreateHistory();

            // Act
            var result = NotificationOutboxFactory.Create(
                claim, history);

            // Assert
            var notification = Assert.Single(result);

            Assert.Equal(
                NotificationStatus.Failed,
                notification.Status);

            Assert.Equal(
                claim.ClaimId,
                notification.ClaimId);

            Assert.Equal(
                "No valid opted-in customer contact details.",
                notification.FailureReason);

            Assert.Equal(
                0,
                notification.RetryCount);

            Assert.Null(notification.Recipient);
            Assert.Null(notification.Channel);
            Assert.Null(notification.NextRetryAt);
            Assert.Null(notification.SentAt);

            Assert.False(
                string.IsNullOrWhiteSpace(
                    notification.IdempotencyKey));

            Assert.Same(
                history,
                notification.ClaimStatusHistory);
        }

        // TEST 4: Under Assessment does not require notification

        [Fact]
        public void Create_UnderAssessment_ReturnsEmptyNotifications()
        {
            // Arrange
            var claim = CreateClaim();

            claim.Status = ClaimStatus.UnderAssessment;

            var history = CreateHistory(
                ClaimStatus.UnderAssessment,
                ClaimStatus.Lodged);

            // Act
            var result = NotificationOutboxFactory.Create(
                claim, history);

            // Assert
            Assert.Empty(result);
        }
    }
}
