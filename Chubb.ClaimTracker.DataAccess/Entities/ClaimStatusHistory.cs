using Chubb.ClaimTracker.DataAccess.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.DataAccess.Entities
{
    public class ClaimStatusHistory
    {
        public long Id { get; set; }

        public string ClaimId { get; set; } = string.Empty;

        public ClaimStatus FromStatus { get; set; }

        public ClaimStatus ToStatus { get; set; }

        public string ChangedBy { get; set; } = string.Empty;

        public DateTime ChangedAt { get; set; }

        public string? Reason { get; set; }

        public Claim Claim { get; set; } = null!;
    }
}
