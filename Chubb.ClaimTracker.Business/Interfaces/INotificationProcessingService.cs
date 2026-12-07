using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Interfaces
{
    public interface INotificationProcessingService
    {
        Task ProcessPendingNotificationsAsync(
            CancellationToken cancellationToken = default);
    }
}
