using Chubb.ClaimTracker.DataAccess.Context;
using Chubb.ClaimTracker.DataAccess.Interfaces;

namespace Chubb.ClaimTracker.DataAccess.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ClaimDbContext _context;

        public IClaimRepository Claims { get; }

        public IClaimStatusHistoryRepository ClaimStatusHistory { get; }

        public INotificationRepository Notifications { get; }
        public IVendorMessageReceiptRepository VendorMessageReceipts { get; }

        public UnitOfWork(
            ClaimDbContext context,
            IClaimRepository claimRepository,
            IClaimStatusHistoryRepository claimStatusHistoryRepository,
            INotificationRepository notificationRepository,
            IVendorMessageReceiptRepository vendorMessageReceiptsRepository)
        {
            _context = context;
            Claims = claimRepository;
            ClaimStatusHistory = claimStatusHistoryRepository;
            Notifications = notificationRepository;
            VendorMessageReceipts = vendorMessageReceiptsRepository;
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}