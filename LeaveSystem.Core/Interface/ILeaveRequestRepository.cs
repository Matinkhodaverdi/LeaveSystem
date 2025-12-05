using LeaveSystem.Core.Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveSystem.Core.Interface
{
    public interface ILeaveRequestRepository
    {
        Task<List<LeaveRequest>> GetAll();
        Task<LeaveRequest> GetByEmployeeIdAsync(int employeeId);
        Task<LeaveRequest> GetPenddingRequestForManagerAsync(int managerId);
        int Add(LeaveRequest leaveRequest);
        void Update(LeaveRequest leaveRequest);

    }
}
