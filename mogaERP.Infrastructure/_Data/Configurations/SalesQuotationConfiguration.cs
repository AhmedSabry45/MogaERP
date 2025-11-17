namespace mogaERP.Infrastructure._Data.Configurations
{
    public class SalesQuotationConfiguration : IEntityTypeConfiguration<SalesQuotation>
    {
        public void Configure(EntityTypeBuilder<SalesQuotation> builder)
        {
            builder.ToTable("SalesQuotations", schema: SchemaNames.Sales);

            builder.HasMany(q => q.Items)
                .WithOne(i => i.Quotation)
                .HasForeignKey(i => i.QuotationId);

            builder.HasMany(q => q.PaymentTerms)
                .WithOne(p => p.Quotation)
                .HasForeignKey(p => p.QuotationId);

            builder.Property(q => q.QuotationNumber)
                .IsRequired()
                .HasMaxLength(50);
        }
    }

    public class QuotationItemConfiguration : IEntityTypeConfiguration<QuotationItem>
    {
        public void Configure(EntityTypeBuilder<QuotationItem> builder)
        {
            builder.ToTable("QuotationItems", schema: SchemaNames.Sales);

            builder.Property(qi => qi.UnitPrice).HasColumnType("decimal(18,2)");
            builder.Property(qi => qi.Quantity).HasColumnType("decimal(18,2)");
        }
    }

    public class PaymentTermConfiguration : IEntityTypeConfiguration<PaymentTerm>
    {
        public void Configure(EntityTypeBuilder<PaymentTerm> builder)
        {
            builder.ToTable("PaymentTerms", schema: SchemaNames.Sales);
            builder.Property(pt => pt.Percentage).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(pt => pt.Condition).HasMaxLength(200).IsRequired();
        }
    }
}
