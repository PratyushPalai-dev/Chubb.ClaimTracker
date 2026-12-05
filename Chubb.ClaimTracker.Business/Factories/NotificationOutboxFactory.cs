using Chubb.ClaimTracker.Business.Rules;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Factories
{

        public static class NotificationOutboxFactory
        {
            public static IReadOnlyList<Notification> Create(
                Claim claim,
                ClaimStatusHistory history)
            {
                var notifications = new List<Notification>();

                // 1. Check whether notification is required
                if (!ClaimNotificationRules.IsNotificationRequired(
                        history.ToStatus))
                {
                    return notifications;
                }

                // 2. Prepare template and payload
                var templateName = NotificationTemplateRules
                    .GetTemplateName(history.ToStatus);

                var payload = NotificationPayloadFactory.Create(
                    claim,
                    history.ToStatus,
                    history.Reason,
                    history.ChangedAt);

                // 3. Create Email notification
                if (claim.IsEmailOptedIn &&
                    CustomerContactRules.IsValidEmail(claim.Email))
                {
                    notifications.Add(CreateNotification(
                        claim,
                        history,
                        claim.Email!.Trim(),
                        "Email",
                        templateName,
                        payload));
                }

                // 4. Create SMS notification
                if (claim.IsSmsOptedIn &&
                    CustomerContactRules.IsValidPhoneNumber(
                        claim.PhoneNumber))
                {
                    notifications.Add(CreateNotification(
                        claim,
                        history,
                        claim.PhoneNumber!.Trim(),
                        "SMS",
                        templateName,
                        payload));
                }

                // 5. Handle no valid opted-in contact
                if (notifications.Count == 0)
                {
                    notifications.Add(new Notification
                    {
                        ClaimId = claim.ClaimId,
                        ClaimStatusHistory = history,
                        TemplateName = templateName,
                        Payload = payload,
                        Status = NotificationStatus.Failed,
                        IdempotencyKey = Guid.NewGuid().ToString(),
                        RetryCount = 0,
                        CreatedAt = history.ChangedAt,
                        FailureReason =
                            "No valid opted-in customer contact details."
                    });
                }

                return notifications;
            }

            private static Notification CreateNotification(
                Claim claim,
                ClaimStatusHistory history,
                string recipient,
                string channel,
                string templateName,
                string payload)
            {
                return new Notification
                {
                    ClaimId = claim.ClaimId,
                    ClaimStatusHistory = history,
                    Recipient = recipient,
                    Channel = channel,
                    TemplateName = templateName,
                    Payload = payload,
                    Status = NotificationStatus.Pending,
                    IdempotencyKey = Guid.NewGuid().ToString(),
                    RetryCount = 0,
                    CreatedAt = history.ChangedAt,
                    NextRetryAt = history.ChangedAt
                };
            }
        
    }
}

