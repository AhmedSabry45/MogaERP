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

            builder.Property(i => i.Date)
                .IsRequired(false);

            builder.Property(i => i.Discount).HasColumnType("decimal(18,2)");
            builder.Property(i => i.Total).HasColumnType("decimal(18,2)");
            builder.Property(i => i.Subtotal).HasColumnType("decimal(18,2)");
            builder.Property(i => i.TotalWithholdingTax).HasColumnType("decimal(18,2)");
            builder.Property(i => i.TaxPercentage).HasColumnType("decimal(18,2)");
            builder.Property(i => i.TaxAmount).HasColumnType("decimal(18,2)");
            builder.Property(i => i.TotalWithTax).HasColumnType("decimal(18,2)");
            builder.Property(i => i.PaidAmount).HasColumnType("decimal(18,2)");
            builder.Property(i => i.RemainingAmount).HasColumnType("decimal(18,2)");

            builder.Property(i => i.Description)
                .HasMaxLength(1000);

            builder.Property(i => i.IsTaxIncluded)
                .IsRequired();

            // العلاقات
            builder.HasOne(i => i.Quotation)
                .WithMany()
                .HasForeignKey(i => i.QuotationId)
                .OnDelete(DeleteBehavior.SetNull);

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

            builder.HasOne(i => i.DailyRestriction)
                .WithMany()
                .HasForeignKey(i => i.DailyRestrictionId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(i => i.MaterialIssuePermission)
                .WithMany()
                .HasForeignKey(i => i.MaterialIssuePermissionId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(i => i.SalesReturns)
                .WithMany()
                .HasForeignKey(i => i.ReturnId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(i => i.Items)
                .WithOne(ii => ii.Invoice)
                .HasForeignKey(ii => ii.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.Payments)
                .WithOne(ip => ip.Invoice)
                .HasForeignKey(ip => ip.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.InvoiceNumber).IsUnique();
            builder.HasIndex(x => x.QuotationId);
            builder.HasIndex(x => x.CustomerId);
            builder.HasIndex(x => x.Date);
            builder.HasIndex(x => x.Status);
        }
    }

    public class SalesInvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceItem> builder)
        {
            builder.ToTable("SalesInvoiceItems", schema: SchemaNames.Sales);

            builder.Property(ii => ii.UnitPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(ii => ii.Quantity)
                .HasColumnType("decimal(18,2)");

            builder.Property(ii => ii.LineTotal)
                .HasColumnType("decimal(18,2)");

            builder.Property(ii => ii.ItemWithholdingTaxAmount)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(ii => ii.Invoice)
                .WithMany(i => i.Items)
                .HasForeignKey(ii => ii.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ii => ii.Item)
                .WithMany()
                .HasForeignKey(ii => ii.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ii => ii.WithholdingTax)
                .WithMany()
                .HasForeignKey(ii => ii.WithholdingTaxId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(x => x.InvoiceId);
            builder.HasIndex(x => x.ItemId);
        }
    }

    public class SalesInvoicePaymentConfiguration : IEntityTypeConfiguration<InvoicePayment>
    {
        public void Configure(EntityTypeBuilder<InvoicePayment> builder)
        {
            builder.ToTable("SalesInvoicePayments", schema: SchemaNames.Sales);

            builder.Property(ip => ip.Amount)
                .HasColumnType("decimal(18,2)");

            builder.Property(ip => ip.PaymentDate)
                .IsRequired();

            builder.Property(ip => ip.DocumentNumber)
                .HasMaxLength(100);

            builder.HasOne(ip => ip.Invoice)
                .WithMany(i => i.Payments)
                .HasForeignKey(ip => ip.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.InvoiceId);
            builder.HasIndex(x => x.PaymentDate);
            builder.HasIndex(x => x.PaymentType);
        }
    }
}