using Chubb.ClaimTracker.DataAccess.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Rules
{
    public static class ClaimNotificationRules
    {
        public static bool IsNotificationRequired(
            ClaimStatus newStatus)
        {
            return newStatus switch
            {
                ClaimStatus.Lodged => true,
                ClaimStatus.UnderAssessment => false,
                ClaimStatus.AwaitingDocuments => true,
                ClaimStatus.Approved => true,
                ClaimStatus.RepairInProgress => true,
                ClaimStatus.Settled => true,
                ClaimStatus.Rejected => true,
                _ => false
            };
        }
    }
}
