using Chubb.ClaimTracker.Business.Options;
using Chubb.ClaimTracker.Business.Services;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Tests.Services
{
    public class NotificationRetryPolicyTests
    {
        private readonly NotificationRetryPolicy _retryPolicy;

        public NotificationRetryPolicyTests()
        {
            var options = Options.Create(
                new NotificationProcessingOptions
                {
                    InitialRetryDelaySeconds = 5,
                    MaxRetryDelaySeconds = 300,
                    MaxRetryWindowHours = 23
                });

            _retryPolicy = new NotificationRetryPolicy(options);
        }

        // TEST 1: Exponential backoff and maximum delay

        [Theory]
        [InlineData(1, 5)]
        [InlineData(2, 10)]
        [InlineData(3, 20)]
        [InlineData(4, 40)]
        [InlineData(5, 80)]
        [InlineData(6, 160)]
        [InlineData(7, 300)]
        [InlineData(10, 300)]
        public void GetRetryDelay_ReturnsExpectedExponentialDelay(
            int retryCount,
            int expectedSeconds)
        {
            // Act
            var result = _retryPolicy.GetRetryDelay(retryCount);

            // Assert
            Assert.Equal(
                TimeSpan.FromSeconds(expectedSeconds),
                result);
        }

        // TEST 2: Vendor Retry-After takes priority
        // when it exceeds exponential delay.

        [Theory]
        [InlineData(1, 30, 30)]
        [InlineData(2, 3, 10)]
        [InlineData(3, 60, 60)]
        [InlineData(10, 600, 600)]
        public void GetRetryDelay_WithRetryAfter_ReturnsGreaterDelay(
            int retryCount,
            int retryAfterSeconds,
            int expectedSeconds)
        {
            // Arrange
            var retryAfter =
                TimeSpan.FromSeconds(retryAfterSeconds);

            // Act
            var result = _retryPolicy.GetRetryDelay(
                retryCount,
                retryAfter);

            // Assert
            Assert.Equal(
                TimeSpan.FromSeconds(expectedSeconds),
                result);
        }

        // TEST 3: Retry is allowed before deadline

        [Fact]
        public void CanRetry_BeforeDeadline_ReturnsTrue()
        {
            // Arrange
            var firstAttemptAt = new DateTime(
                2026, 12, 7, 0, 0, 0,
                DateTimeKind.Utc);

            var nextAttemptAt =
                firstAttemptAt.AddHours(22);

            // Act
            var result = _retryPolicy.CanRetry(
                firstAttemptAt,
                nextAttemptAt);

            // Assert
            Assert.True(result);
        }

        // TEST 4: Retry at or after deadline is rejected

        [Theory]
        [InlineData(23)]
        [InlineData(24)]
        [InlineData(25)]
        public void CanRetry_AtOrAfterDeadline_ReturnsFalse(
            int elapsedHours)
        {
            // Arrange
            var firstAttemptAt = new DateTime(
                2026, 12, 7, 0, 0, 0,
                DateTimeKind.Utc);

            var nextAttemptAt =
                firstAttemptAt.AddHours(elapsedHours);

            // Act
            var result = _retryPolicy.CanRetry(
                firstAttemptAt,
                nextAttemptAt);

            // Assert
            Assert.False(result);
        }
    }
}
