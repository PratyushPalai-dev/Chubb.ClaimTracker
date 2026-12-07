using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Options
{
    public class NotificationProcessingOptions
    {
        public const string SectionName =
            "NotificationProcessing";

        public int BatchSize { get; set; } = 10;

        public int PollingIntervalSeconds { get; set; } = 5;

        public int InitialRetryDelaySeconds { get; set; } = 5;

        public int MaxRetryDelaySeconds { get; set; } = 300;

        public int MaxRetryWindowHours { get; set; } = 23;
    }
}
