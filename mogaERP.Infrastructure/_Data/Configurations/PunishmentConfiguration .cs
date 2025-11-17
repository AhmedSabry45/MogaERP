using mogaERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace mogaERP.Infrastructure._Data.Configurations.HR;

public class PunishmentConfiguration : IEntityTypeConfiguration<Punishment>
{
    public void Configure(EntityTypeBuilder<Punishment> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.PunishmentType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.DeductionReason)
            .HasMaxLength(250);

        builder.Property(p => p.Notes)
            .HasMaxLength(500);

        builder.HasOne(p => p.Staff)
            .WithMany()
            .HasForeignKey(p => p.StaffId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
