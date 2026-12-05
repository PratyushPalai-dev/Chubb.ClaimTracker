using Chubb.ClaimTracker.DataAccess.Enums;

namespace Chubb.ClaimTracker.Business.Rules
{
    public static class NotificationTemplateRules
    {
        public static string GetTemplateName(
            ClaimStatus status)
        {
            return status switch
            {
                ClaimStatus.Lodged =>
                    "claim_received",

                ClaimStatus.AwaitingDocuments =>
                    "documents_required",

                ClaimStatus.Approved =>
                    "claim_approved",

                ClaimStatus.RepairInProgress =>
                    "repair_in_progress",

                ClaimStatus.Settled =>
                    "claim_settled",

                ClaimStatus.Rejected =>
                    "claim_rejected",

                _ => throw new InvalidOperationException(
                    $"No notification template for {status}.")
            };
        }
    }
}