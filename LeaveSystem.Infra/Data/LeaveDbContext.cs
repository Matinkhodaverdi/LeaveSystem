using LeaveSystem.Infra.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveSystem.Infra.Data
{
    public class LeaveDbContext : DbContext
    {
        public LeaveDbContext(DbContextOptions<LeaveDbContext> options):base(options) 
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration()); 
            modelBuilder.ApplyConfiguration(new LeaveRequestConfiguration());

        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveRequest> leaveRequests { get; set; }
    }


    #region LeaveContextFactory
    public class LeaveContextFactory : IDesignTimeDbContextFactory<LeaveDbContext>
    {
        public LeaveDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LeaveDbContext>();
            optionsBuilder.UseSqlServer(@"Server = DESKTOP-0P9JS9N\MSSQLSERVER1; Database = LeaveSystem_Db; Trusted_Connection = True; TrustServerCertificate = True; ");
            return new LeaveDbContext(optionsBuilder.Options);
        }
    }

    #endregion

}
