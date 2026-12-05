using System.ComponentModel.DataAnnotations;
using Chubb.ClaimTracker.DataAccess.Enums;

namespace Chubb.ClaimTracker.Business.DTOs.Requests
{
    public class UpdateClaimStatusRequest
    {
        [Required]
        public ClaimStatus? NewStatus { get; set; }

        [MaxLength(1000)]
        public string? Reason { get; set; }

        [Required]
        [MinLength(8)]
        [MaxLength(8)]
        public byte[] RowVersion { get; set; } = [];
    }
}