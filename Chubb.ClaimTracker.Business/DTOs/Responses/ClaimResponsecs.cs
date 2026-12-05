using Chubb.ClaimTracker.DataAccess.Enums;

namespace Chubb.ClaimTracker.Business.DTOs.Responses
{
    public class ClaimResponse
    {
        public string ClaimId { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public ClaimStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public byte[] RowVersion { get; set; } = [];

        public IReadOnlyList<ClaimStatus> AllowedNextStatuses
        {
            get;
            set;
        } = [];
    }
}