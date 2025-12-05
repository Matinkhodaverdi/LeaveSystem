using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveSystem.Core.Enums
{
    public enum LeaveRequestStatus
    {
        pending = 0,
        Approved = 1,
        Cancelled = 2,
        Rejected = 3,
    }
}
