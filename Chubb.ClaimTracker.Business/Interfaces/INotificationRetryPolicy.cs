using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Interfaces
{
    public interface INotificationRetryPolicy
    {
        TimeSpan GetRetryDelay(
            int retryCount,
            TimeSpan? retryAfter = null);

        bool CanRetry(
            DateTime firstAttemptAt,
            DateTime nextAttemptAt);
    }
}
