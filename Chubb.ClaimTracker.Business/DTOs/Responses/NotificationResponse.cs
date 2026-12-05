using Chubb.ClaimTracker.DataAccess.Enums;

namespace Chubb.ClaimTracker.Business.DTOs.Responses
{
    public class NotificationResponse
    {
        public long Id { get; set; }

        public long? ClaimStatusHistoryId { get; set; }

        public string? Channel { get; set; }

        public string TemplateName { get; set; } = string.Empty;

        public NotificationStatus Status { get; set; }

        public int RetryCount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? SentAt { get; set; }

        public DateTime? NextRetryAt { get; set; }

        public string? FailureReason { get; set; }
    }
}