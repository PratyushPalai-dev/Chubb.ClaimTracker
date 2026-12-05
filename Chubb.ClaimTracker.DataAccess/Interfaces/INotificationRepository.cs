using Chubb.ClaimTracker.DataAccess.Entities;

namespace Chubb.ClaimTracker.DataAccess.Interfaces
{
    public interface INotificationRepository
    {
        void Add(Notification notification);

        Task<IReadOnlyList<Notification>>
            GetByClaimIdAsync(
                string claimId,
                CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Notification>>
            GetPendingNotificationsAsync(
                DateTime currentUtcTime,
                int batchSize,
                CancellationToken cancellationToken = default);
    }
}