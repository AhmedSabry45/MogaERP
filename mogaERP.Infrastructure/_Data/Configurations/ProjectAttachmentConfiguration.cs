
namespace mogaERP.Infrastructure._Data.Configurations;
public class ProjectAttachmentConfiguration : IEntityTypeConfiguration<ProjectAttachment>
{
    public void Configure(EntityTypeBuilder<ProjectAttachment> builder)
    {
        builder.ToTable("ProjectAttachments", SchemaNames.Sales);

        builder.Property(pa => pa.FileName)
            .IsRequired()
            .HasMaxLength(750);

        builder.Property(pa => pa.FileUrl)
            .IsRequired()
            .HasMaxLength(1000);
    }
}
