using LeaveSystem.Core.Enums;
using LeaveSystem.Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveSystem.Core.Domains
{
    public class Employee
    {
        public int Id { get; set; }
        public FullName FullName { get; set; } = null!;
        public PersonnelCode PersonnelCode { get; set; } = null!;
        public Department Department { get; set; }
        public int? ManagerId { get; set; }
        public Employee? Manager { get; set; }

        public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    }
}
