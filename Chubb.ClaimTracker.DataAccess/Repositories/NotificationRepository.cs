using Chubb.ClaimTracker.DataAccess.Context;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Enums;
using Chubb.ClaimTracker.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Chubb.ClaimTracker.DataAccess.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ClaimDbContext _context;

        public NotificationRepository(ClaimDbContext context)
        {
            _context = context;
        }

        public void Add(Notification notification)
        {
            _context.Notifications.Add(notification);
        }

        public async Task<IReadOnlyList<Notification>>
            GetByClaimIdAsync(
                string claimId,
                CancellationToken cancellationToken = default)
        {
            return await _context.Notifications
                .AsNoTracking()
                .Where(x => x.ClaimId == claimId)
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Notification>>
            GetPendingNotificationsAsync(
                DateTime currentUtcTime,
                int batchSize,
                CancellationToken cancellationToken = default)
        {
            return await _context.Notifications
                .AsTracking()
                .Where(x => x.Status == NotificationStatus.Pending
                    && (x.NextRetryAt == null
                        || x.NextRetryAt <= currentUtcTime))
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .Take(batchSize)
                .ToListAsync(cancellationToken);
        }
    }
}