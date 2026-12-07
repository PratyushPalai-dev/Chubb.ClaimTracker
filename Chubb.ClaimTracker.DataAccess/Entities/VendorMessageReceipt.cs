using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.DataAccess.Entities
{
    public class VendorMessageReceipt
    {
            public long Id { get; set; }

            public string IdempotencyKey { get; set; }
                = string.Empty;

            public string MessageId { get; set; }
                = string.Empty;

            public DateTime CreatedAt { get; set; }

            public DateTime ExpiresAt { get; set; }
        
    }
}
