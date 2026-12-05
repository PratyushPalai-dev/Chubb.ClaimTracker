using Chubb.ClaimTracker.DataAccess.Context;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Chubb.ClaimTracker.DataAccess.Repositories
{
    public class ClaimStatusHistoryRepository
        : IClaimStatusHistoryRepository
    {
        private readonly ClaimDbContext _context;

        public ClaimStatusHistoryRepository(
            ClaimDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ClaimStatusHistory>>
            GetByClaimIdAsync(
                string claimId,
                CancellationToken cancellationToken = default)
        {
            return await _context.Set<ClaimStatusHistory>()
                .AsNoTracking()
                .Where(x => x.ClaimId == claimId)
                .OrderByDescending(x => x.ChangedAt)
                .ThenByDescending(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        public void Add(ClaimStatusHistory history)
        {
            _context.Set<ClaimStatusHistory>().Add(history);
        }
    }
}