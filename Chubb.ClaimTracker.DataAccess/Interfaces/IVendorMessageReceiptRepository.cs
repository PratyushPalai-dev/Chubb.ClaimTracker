using Chubb.ClaimTracker.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.DataAccess.Interfaces
{
    public interface IVendorMessageReceiptRepository
    {
        Task<VendorMessageReceipt?> GetByIdempotencyKeyAsync(
           string idempotencyKey,
           CancellationToken cancellationToken = default);

        void Add(VendorMessageReceipt receipt);

        void Remove(VendorMessageReceipt receipt);
    }
}
