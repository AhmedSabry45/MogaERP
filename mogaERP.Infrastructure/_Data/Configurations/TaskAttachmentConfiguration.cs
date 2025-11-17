using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Infrastructure._Data.Configurations
{
    public class TaskAttachmentConfiguration : IEntityTypeConfiguration<TaskAttachment>
    {
        public void Configure(EntityTypeBuilder<TaskAttachment> builder)
        {
            builder.ToTable("TaskAttachments", SchemaNames.HR);

            builder.HasOne(a => a.Task)
                   .WithMany(t => t.TaskAttachments)
                   .HasForeignKey(a => a.TaskManagementId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
