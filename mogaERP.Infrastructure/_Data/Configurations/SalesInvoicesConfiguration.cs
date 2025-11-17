namespace mogaERP.Infrastructure._Data.Configurations
{
    public class SalesInvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("SalesInvoices", schema: SchemaNames.Sales);

            builder.Property(i => i.InvoiceNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(i => i.IsTaxIncluded)
                .IsRequired();

            builder.HasIndex(x => x.QuotationId).IsUnique(false);

            builder.HasOne(i => i.Customer)
                .WithMany()
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.RevenueType)
                .WithMany()
                .HasForeignKey(i => i.RevenueTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Tax)
                .WithMany()
                .HasForeignKey(i => i.TaxId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

    public class SalesInvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceItem> builder)
        {
            builder.ToTable("SalesInvoiceItems", schema: SchemaNames.Sales);

            builder.Property(ii => ii.UnitPrice).HasColumnType("decimal(18,2)");
            builder.Property(ii => ii.Quantity).HasColumnType("decimal(18,2)");
        }
    }
}
