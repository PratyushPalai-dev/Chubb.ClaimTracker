using Chubb.ClaimTracker.DataAccess.Context;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Chubb.ClaimTracker.DataAccess.Repositories
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly ClaimDbContext _context;

        public ClaimRepository(ClaimDbContext context)
        {
            _context = context;
        }

        public async Task<Claim?> GetByIdAsync(
            string claimId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Claims
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.ClaimId == claimId,
                    cancellationToken);
        }

        public async Task<Claim?> GetByIdForUpdateAsync(
            string claimId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Claims
                .AsTracking()
                .FirstOrDefaultAsync(
                    x => x.ClaimId == claimId,
                    cancellationToken);
        }

        public async Task<bool> ExistsAsync(
            string claimId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Claims
                .AnyAsync(
                    x => x.ClaimId == claimId,
                    cancellationToken);
        }

        public void SetOriginalRowVersion(
            Claim claim,
            byte[] rowVersion)
        {
            _context.Entry(claim)
                .Property(x => x.RowVersion)
                .OriginalValue = rowVersion;
        }
    }
}