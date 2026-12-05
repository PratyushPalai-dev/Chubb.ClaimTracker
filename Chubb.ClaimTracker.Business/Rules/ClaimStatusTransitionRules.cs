using Chubb.ClaimTracker.DataAccess.Enums;

namespace Chubb.ClaimTracker.Business.Rules
{
    public static class ClaimStatusTransitionRules
    {
        public static IReadOnlyList<ClaimStatus>
            GetAllowedNextStatuses(ClaimStatus currentStatus)
        {
            return currentStatus switch
            {
                ClaimStatus.Lodged =>
                    new[]
                    {
                        ClaimStatus.UnderAssessment,
                        ClaimStatus.Rejected
                    },

                ClaimStatus.UnderAssessment =>
                    new[]
                    {
                        ClaimStatus.AwaitingDocuments,
                        ClaimStatus.Approved,
                        ClaimStatus.Rejected
                    },

                ClaimStatus.AwaitingDocuments =>
                    new[]
                    {
                        ClaimStatus.UnderAssessment
                    },

                ClaimStatus.Approved =>
                    new[]
                    {
                        ClaimStatus.RepairInProgress,
                        ClaimStatus.Settled
                    },

                ClaimStatus.RepairInProgress =>
                    new[]
                    {
                        ClaimStatus.Settled
                    },

                ClaimStatus.Settled =>
                    Array.Empty<ClaimStatus>(),

                ClaimStatus.Rejected =>
                    Array.Empty<ClaimStatus>(),

                _ => Array.Empty<ClaimStatus>()
            };
        }

        public static bool IsValidTransition(
            ClaimStatus currentStatus,
            ClaimStatus newStatus)
        {
            return GetAllowedNextStatuses(currentStatus)
                .Contains(newStatus);
        }
        public static bool IsRejectionReasonValid(ClaimStatus newStatus, string? reason)
        {
            if (newStatus != ClaimStatus.Rejected)
            {
                return true;
            }

            return !string.IsNullOrWhiteSpace(reason);
        }
    }
}