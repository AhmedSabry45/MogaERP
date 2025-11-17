
namespace mogaERP.Infrastructure._Data.Configurations;
public class DispensePermissionConfiguration : IEntityTypeConfiguration<DispensePermission>
{
    public void Configure(EntityTypeBuilder<DispensePermission> builder)
    {
        builder.ToTable("DispensePermissions", SchemaNames.Accounting);

        builder.Property(dp => dp.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(dp => dp.DispenseTo)
            .HasMaxLength(350);

        builder.Property(dp => dp.Notes)
            .HasMaxLength(1000);
    }
}
