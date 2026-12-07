using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Options
{
 
        public class MessagingVendorOptions
        {
            public const string SectionName = "MessagingVendor";

            public string BaseUrl { get; set; } = string.Empty;

            public int TimeoutSeconds { get; set; } = 10;
        }
    
}
