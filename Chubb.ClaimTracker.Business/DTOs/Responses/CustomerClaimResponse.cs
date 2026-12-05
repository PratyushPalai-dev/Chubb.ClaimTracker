using Chubb.ClaimTracker.DataAccess.Enums;

namespace Chubb.ClaimTracker.Business.DTOs.Responses
{
    public class CustomerClaimResponse
    {
        public string ClaimId { get; set; } = string.Empty;

        public ClaimStatus Status { get; set; }

        public string StatusTitle { get; set; } = string.Empty;

        public string StatusDescription { get; set; } = string.Empty;

        public string NextAction { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}