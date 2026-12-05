using Chubb.ClaimTracker.DataAccess.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.DataAccess.Entities
{
    public class Notification
    {
        public long Id { get; set; }

        public string ClaimId { get; set; } = string.Empty;

        public long? ClaimStatusHistoryId { get; set; }

        public string? Recipient { get; set; }

        public string? Channel { get; set; }

        public string TemplateName { get; set; } = string.Empty;

        public string Payload { get; set; } = string.Empty;

        public NotificationStatus Status { get; set; }
            = NotificationStatus.Pending;

        public string IdempotencyKey { get; set; }
            = Guid.NewGuid().ToString();

        public int RetryCount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? FirstAttemptAt { get; set; }

        public DateTime? LastAttemptAt { get; set; }

        public DateTime? NextRetryAt { get; set; }

        public DateTime? SentAt { get; set; }

        public string? VendorMessageId { get; set; }

        public string? FailureReason { get; set; }

        public Claim Claim { get; set; } = null!;

        public ClaimStatusHistory? ClaimStatusHistory { get; set; }
    }
}
