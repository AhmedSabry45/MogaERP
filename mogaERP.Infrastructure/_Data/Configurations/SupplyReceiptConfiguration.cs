
namespace mogaERP.Infrastructure._Data.Configurations;
public class SupplyReceiptConfiguration : IEntityTypeConfiguration<SupplyReceipt>
{
    public void Configure(EntityTypeBuilder<SupplyReceipt> builder)
    {
        builder.ToTable("SupplyReceipts", SchemaNames.Accounting);

        builder.Property(e => e.Date)
            .HasColumnType("date");

        builder.Property(e => e.ReceivedFrom)
            .HasMaxLength(250);

        builder.Property(e => e.Description)
            .HasMaxLength(750);

        builder.Property(e => e.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
    }
}
