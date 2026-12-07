using Chubb.ClaimTracker.Business.DTOs.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Interfaces
{
    public interface IMessagingVendor
    {
        Task<MessagingVendorResult> SendAsync(
            MessagingVendorRequest request,
            string idempotencyKey,
            CancellationToken cancellationToken = default);
    }
}
