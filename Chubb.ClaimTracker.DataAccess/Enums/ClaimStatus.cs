using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.DataAccess.Enums
{
    public enum ClaimStatus
    {
        Lodged = 1,
        UnderAssessment = 2,
        AwaitingDocuments = 3,
        Approved = 4,
        RepairInProgress = 5,
        Settled = 6,
        Rejected = 7
    }
}
