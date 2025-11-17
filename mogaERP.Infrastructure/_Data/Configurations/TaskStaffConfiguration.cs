using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using mogaERP.Domain.Entities;

namespace mogaERP.Infrastructure._Data.Configurations
{
    public class TaskStaffConfiguration : IEntityTypeConfiguration<TaskManagement>
    {
        public void Configure(EntityTypeBuilder<TaskManagement> builder)
        {
            builder
                .HasMany(t => t.AssignedStaff)
                .WithMany(s => s.Tasks)
                .UsingEntity<Dictionary<string, object>>(
                    "TaskStaff",
                    j => j
                        .HasOne<Staff>()
                        .WithMany()
                        .HasForeignKey("StaffId")
                        .HasConstraintName("FK_TaskStaff_Staff")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne<TaskManagement>()
                        .WithMany()
                        .HasForeignKey("TaskManagementId")
                        .HasConstraintName("FK_TaskStaff_TaskManagement")
                        .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.ToTable("TaskStaff", "HR");
                        j.HasKey("TaskManagementId", "StaffId");
                    }
                );
        }
    }
}
