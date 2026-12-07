using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.DTOs.Messaging
{
    public class MessagingVendorResult
    {
        public HttpStatusCode StatusCode { get; set; }

        public string? MessageId { get; set; }

        public TimeSpan? RetryAfter { get; set; }

        public string? ErrorMessage { get; set; }

        public bool IsSuccess =>
            StatusCode == HttpStatusCode.Accepted;
    }
}
