
namespace mogaERP.Infrastructure._Data.Configurations;
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects", SchemaNames.Sales);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.ImageUrl)
            .HasMaxLength(1000);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.Budget)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
    }
}
