using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Enums;
using System.Text.Json;

namespace Chubb.ClaimTracker.Business.Factories
{
    public static class NotificationPayloadFactory
    {
        public static string Create(
            Claim claim,
            ClaimStatus status,
            string? reason,
            DateTime changedAt)
        {
            var payload = new
            {
                claimId = claim.ClaimId,
                customerName = claim.CustomerName,
                status = status.ToString(),

                reason = status is ClaimStatus.Rejected
                    or ClaimStatus.AwaitingDocuments
                    ? reason
                    : null,

                changedAt = changedAt
            };

            return JsonSerializer.Serialize(payload);
        }
    }
}