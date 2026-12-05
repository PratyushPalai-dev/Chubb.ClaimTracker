using Chubb.ClaimTracker.DataAccess.Entities;

namespace Chubb.ClaimTracker.DataAccess.Interfaces
{
    public interface IClaimRepository
    {
        Task<Claim?> GetByIdAsync(
            string claimId,
            CancellationToken cancellationToken = default);

        Task<Claim?> GetByIdForUpdateAsync(
            string claimId,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(
            string claimId,
            CancellationToken cancellationToken = default);

        void SetOriginalRowVersion(
            Claim claim,
            byte[] rowVersion);
    }
}