using Chubb.ClaimTracker.DataAccess.Enums;

namespace Chubb.ClaimTracker.Business.DTOs.Responses
{
    public class ClaimStatusHistoryResponse
    {
        public long Id { get; set; }

        public ClaimStatus FromStatus { get; set; }

        public ClaimStatus ToStatus { get; set; }

        public string ChangedBy { get; set; } = string.Empty;

        public DateTime ChangedAt { get; set; }

        public string? Reason { get; set; }
    }
}