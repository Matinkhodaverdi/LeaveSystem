using LeaveSystem.Core.Domains;
using LeaveSystem.Core.Enums;
using LeaveSystem.Core.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeaveSystem.Infra.Data.Entities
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


    #region Fluent Api
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");
            builder.HasKey(e => e.Id);


            builder.OwnsOne(e => e.FullName, n =>
            {
                n.Property(x => x.FirstName).HasColumnName("FirstName").HasMaxLength(50).IsRequired();
                n.Property(x => x.LastName).HasColumnName("LastName").HasMaxLength(50).IsRequired();
            });

            builder.OwnsOne(e => e.PersonnelCode, p =>
            {
                p.Property(x => x.Value).HasColumnName("PersonnelCode").HasMaxLength(6).IsRequired();
            });

            builder.Property(e => e.Department).HasConversion<int>();


            builder.HasMany(e => e.Subordinates)
                   .WithOne(e => e.Manager)
                   .HasForeignKey(e => e.ManagerId)
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(e => e.LeaveRequests)
                   .WithOne(e => e.Employee)
                   .HasForeignKey(e => e.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

        }

    }

    #endregion



}
