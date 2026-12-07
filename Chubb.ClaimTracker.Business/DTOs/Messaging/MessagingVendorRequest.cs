using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.DTOs.Messaging
{
    public class MessagingVendorRequest
    {
        public string Recipient { get; set; } = string.Empty;

        public string Template { get; set; } = string.Empty;

        public JsonElement Payload { get; set; }
    }
}
