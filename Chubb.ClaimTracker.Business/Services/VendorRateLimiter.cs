using Chubb.ClaimTracker.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Services
{
    public class VendorRateLimiter : IVendorRateLimiter
    {
        private const int MaxRequests = 5;

        private static readonly TimeSpan Window =
            TimeSpan.FromSeconds(1);

        private readonly Queue<DateTime> _requests = new();

        private readonly object _lock = new();

        public bool TryAcquire(out int retryAfterSeconds)
        {
            lock (_lock)
            {
                var now = DateTime.UtcNow;

                while (_requests.Count > 0 &&
                       now - _requests.Peek() >= Window)
                {
                    _requests.Dequeue();
                }

                if (_requests.Count >= MaxRequests)
                {
                    var retryAfter =
                        _requests.Peek().Add(Window) - now;

                    retryAfterSeconds = Math.Max(
                        1,
                        (int)Math.Ceiling(
                            retryAfter.TotalSeconds));

                    return false;
                }

                _requests.Enqueue(now);

                retryAfterSeconds = 0;

                return true;
            }
        }
    }
}
