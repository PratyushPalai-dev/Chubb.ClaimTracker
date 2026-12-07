using Chubb.ClaimTracker.DataAccess.Interfaces;

namespace Chubb.ClaimTracker.DataAccess.UnitOfWork
{
    public interface IUnitOfWork
    {
        IClaimRepository Claims { get; }

        IClaimStatusHistoryRepository ClaimStatusHistory { get; }

        INotificationRepository Notifications { get; }

        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
        IVendorMessageReceiptRepository VendorMessageReceipts { get; }
    }
}