using LeaveSystem.Core.Domains;
using LeaveSystem.Core.Interface;
using LeaveSystem.Infra.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LeaveRequestDomain = LeaveSystem.Core.Domains.LeaveRequest;
using LeaveRequestEntities = LeaveSystem.Infra.Data.Entities.LeaveRequest;

namespace LeaveSystem.Infra.Data.Repository
{
    public class LeaveRequestRepository :ILeaveRequestRepository
    {
        public LeaveDbContext _db { get; }
        public LeaveRequestRepository(LeaveDbContext db)
        {
            _db = db;
        }

        public async Task<List<LeaveRequestDomain>> GetAll()
        {
            return await _db.leaveRequests.Select(x => new LeaveRequestDomain
            {
                Reason = x.Reason,
                RejectReason = x.RejectReason,
                LeaveDate = x.LeaveDate,
                ApprovedAt = x.ApprovedAt,
                ApprovedManagerId = x.ApprovedManagerId,
                EmployeeId = x.EmployeeId,
                Status = x.Status,
                Id = x.Id,
            }).ToListAsync();
        }

        public async Task<LeaveRequestDomain> GetByEmployeeIdAsync(int employeeId)
        {
            var item = await _db.leaveRequests.Select(x => new LeaveRequestDomain
            {
                Reason = x.Reason,
                RejectReason = x.RejectReason,
                LeaveDate = x.LeaveDate,
                ApprovedAt = x.ApprovedAt,
                ApprovedManagerId = x.ApprovedManagerId,
                EmployeeId = x.EmployeeId,
                Status = x.Status,
                Id = x.Id,

            })
               .FirstOrDefaultAsync(x => x.Id == employeeId);

            if (item == null)
                throw new Exception("Not Found");

            return item;
        }

        public async Task<LeaveRequestDomain> GetPenddingRequestForManagerAsync(int managerId)
        {
            var item = await _db.leaveRequests.Select(x => new LeaveRequestDomain
            {
                Reason = x.Reason,
                RejectReason = x.RejectReason,
                LeaveDate = x.LeaveDate,
                ApprovedAt = x.ApprovedAt,
                ApprovedManagerId = x.ApprovedManagerId,
                EmployeeId = x.EmployeeId,
                Status = x.Status,
                Id = x.Id,
            })
              .FirstOrDefaultAsync(x => x.Id == managerId);

            if (item == null)
                throw new Exception("Not Found");

            return item;
        }

        public int Add(LeaveRequestDomain leaveRequest)
        {
            var model = new LeaveRequestEntities
            {
                Reason = leaveRequest.Reason,
                RejectReason = leaveRequest.RejectReason,
                LeaveDate = leaveRequest.LeaveDate,
                EmployeeId = leaveRequest.EmployeeId,
                ApprovedAt = leaveRequest.ApprovedAt,
                ApprovedManagerId = leaveRequest.ApprovedManagerId,
                Status = leaveRequest.Status,
            };
            _db.leaveRequests.Add(model);
            _db.SaveChanges();
            return model.Id;
        }

        public void Update(LeaveRequestDomain leaveRequest)
        {
            var model = GetLeaveRequest(leaveRequest.Id);
            model.RejectReason = leaveRequest.RejectReason;
            model.Reason = leaveRequest.Reason;
            _db.leaveRequests.Update(model);
            _db.SaveChanges();
        }

        private LeaveRequestEntities GetLeaveRequest(int id)
        {
            var item = _db.leaveRequests.FirstOrDefault(x => x.Id == id);
            if (item == null) throw new Exception("Not Found");

            return item;
        }
    }
}
