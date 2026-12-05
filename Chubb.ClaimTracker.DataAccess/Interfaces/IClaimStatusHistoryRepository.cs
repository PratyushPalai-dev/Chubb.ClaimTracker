using Chubb.ClaimTracker.DataAccess.Entities;

namespace Chubb.ClaimTracker.DataAccess.Interfaces
{
    public interface IClaimStatusHistoryRepository
    {
        Task<IReadOnlyList<ClaimStatusHistory>>
            GetByClaimIdAsync(
                string claimId,
                CancellationToken cancellationToken = default);

        void Add(ClaimStatusHistory history);
    }
}