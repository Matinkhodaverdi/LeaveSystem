using LeaveSystem.Core.Domains;
using LeaveSystem.Core.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EmployeeDomain = LeaveSystem.Core.Domains.Employee;
using EmployeeEntity = LeaveSystem.Infra.Data.Entities.Employee;


namespace LeaveSystem.Infra.Data.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        public LeaveDbContext _db { get; }
        public EmployeeRepository(LeaveDbContext db)
        {
            _db = db;
        }

        public async Task<List<Employee>> GetAll()
        {
            return await _db.Employees.Select(x => new EmployeeDomain
            {
                FullName = x.FullName,
                PersonnelCode = x.PersonnelCode,
                Id = x.Id,
                Department = x.Department,
                ManagerId = x.ManagerId,

            }).ToListAsync();
        }

        public async Task<Employee> GetById(int id)
        {
            var item =await _db.Employees.Select(x => new EmployeeDomain
            {
                Id = x.Id,
                FullName = x.FullName,
                PersonnelCode = x.PersonnelCode,
            })
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item == null)
                throw new Exception("Not Found");

            return item;
        }

        public int Add(EmployeeDomain employee)
        {
            var model = new EmployeeEntity
            {
                FullName = employee.FullName,
                PersonnelCode = employee.PersonnelCode,
                Department = employee.Department,

            };

            _db.Employees.Add(model);
            _db.SaveChanges();
            return model.Id;
        }

        public void Edit(EmployeeDomain employee)
        {
            var model = GetEmployee(employee.Id);
            model.FullName = employee.FullName;
            _db.Employees.Update(model);
            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            var model = GetEmployee(id);
            _db.Remove(model);
            _db.SaveChanges();
        }

        private EmployeeEntity GetEmployee(int id)
        {
            var item = _db.Employees.FirstOrDefault(x => x.Id == id);
            if (item == null)
            {
                throw new Exception("Not Found");
            }
            return item;
        }
    }
}
