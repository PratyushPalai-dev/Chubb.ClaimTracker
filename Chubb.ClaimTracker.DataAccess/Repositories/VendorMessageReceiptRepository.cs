using Chubb.ClaimTracker.DataAccess.Context;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Chubb.ClaimTracker.DataAccess.Repositories
{
    public class VendorMessageReceiptRepository : IVendorMessageReceiptRepository
    {
        private readonly ClaimDbContext _context;

        public VendorMessageReceiptRepository(
            ClaimDbContext context)
        {
            _context = context;
        }

        public async Task<VendorMessageReceipt?>
            GetByIdempotencyKeyAsync(
                string idempotencyKey,
                CancellationToken cancellationToken = default)
        {
            return await _context.VendorMessageReceipts
                .AsTracking()
                .FirstOrDefaultAsync(
                    x => x.IdempotencyKey == idempotencyKey,
                    cancellationToken);
        }

        public void Add(VendorMessageReceipt receipt)
        {
            _context.VendorMessageReceipts.Add(receipt);
        }

        public void Remove(VendorMessageReceipt receipt)
        {
            _context.VendorMessageReceipts.Remove(receipt);
        }
    }
}
