using LeaveSystem.Core.Domains;
using LeaveSystem.Core.Enums;
using LeaveSystem.Core.ValueObjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveSystem.Infra.Data.Entities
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

    public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
    {
        public void Configure(EntityTypeBuilder<LeaveRequest> builder)
        {
            builder.ToTable("LeaveRequests");
            builder.HasKey(e => e.Id);
            builder.OwnsOne(e => e.LeaveDate, leaveDate =>
            {
                leaveDate.Property(e => e.StartDate).HasColumnName("StartDate").IsRequired();
                leaveDate.Property(e => e.EndDate).HasColumnName("EndDate").IsRequired();
            });
            builder.Property(e => e.Status).HasConversion<int>()
         .HasDefaultValue(LeaveRequestStatus.pending);

            builder.Property(e => e.Reason).HasMaxLength(1000).IsRequired(false);

            builder.Property(e => e.RejectReason).HasMaxLength(1000).IsRequired(false);


            builder.HasOne(e => e.ApprovedManager).WithMany()
                .HasForeignKey(e => e.ApprovedManagerId).OnDelete(DeleteBehavior.SetNull);


        }
    }
}
