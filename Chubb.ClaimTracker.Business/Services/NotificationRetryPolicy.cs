using Chubb.ClaimTracker.Business.Interfaces;
using Chubb.ClaimTracker.Business.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Services
{
    public class NotificationRetryPolicy
        : INotificationRetryPolicy
    {
        private readonly NotificationProcessingOptions _options;

        public NotificationRetryPolicy(
            IOptions<NotificationProcessingOptions> options)
        {
            _options = options.Value;
        }

        public TimeSpan GetRetryDelay(
            int retryCount,
            TimeSpan? retryAfter = null)
        {
            var exponent = Math.Clamp(
                retryCount - 1, 0, 30);

            var delaySeconds = Math.Min(
                _options.MaxRetryDelaySeconds,
                _options.InitialRetryDelaySeconds *
                Math.Pow(2, exponent));

            var delay = TimeSpan.FromSeconds(delaySeconds);

            if (retryAfter.HasValue &&
                retryAfter.Value > delay)
            {
                delay = retryAfter.Value;
            }

            return delay;
        }

        public bool CanRetry(
            DateTime firstAttemptAt,
            DateTime nextAttemptAt)
        {
            var retryDeadline = firstAttemptAt.AddHours(
                _options.MaxRetryWindowHours);

            return nextAttemptAt < retryDeadline;
        }
    }
}
