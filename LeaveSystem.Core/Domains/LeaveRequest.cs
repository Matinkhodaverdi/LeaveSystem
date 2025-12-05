using LeaveSystem.Core.Enums;
using LeaveSystem.Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveSystem.Core.Domains
{
    public class LeaveRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public string Reason { get; set; }
        public LeaveRequestStatus Status { get; set; } = LeaveRequestStatus.pending;
        public LeaveDate LeaveDate { get; set; }
        public int? ApprovedManagerId { get; set; }
        public DateTime ApprovedAt { get; set; }
        public Employee? ApprovedManager { get; set; }
        public string RejectReason { get; set; }
    }
}
