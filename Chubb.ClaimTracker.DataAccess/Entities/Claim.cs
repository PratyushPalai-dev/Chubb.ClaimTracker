using Chubb.ClaimTracker.DataAccess.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.DataAccess.Entities
{
    public class Claim
    {
        public string ClaimId { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public bool IsEmailOptedIn { get; set; }

        public bool IsSmsOptedIn { get; set; }

        public ClaimStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
