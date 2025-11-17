using mogaERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace mogaERP.Infrastructure._Data.Configurations
{
    public class SalesReturnConfiguration : IEntityTypeConfiguration<SalesReturns>
    {
        public void Configure(EntityTypeBuilder<SalesReturns> builder)
        {
            builder.ToTable("SalesReturns", schema: SchemaNames.Sales);

            builder.Property(r => r.ReturnNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(r => r.Date)
                .IsRequired();

            builder.Property(r => r.TotalAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(r => r.Description)
                .HasMaxLength(500);

            builder.HasOne(r => r.Customer)
                .WithMany()
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Invoice)
                .WithMany()
                .HasForeignKey(r => r.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class ReturnItemConfiguration : IEntityTypeConfiguration<ReturnItem>
    {
        public void Configure(EntityTypeBuilder<ReturnItem> builder)
        {
            builder.ToTable("ReturnItems", schema: SchemaNames.Sales);

            builder.Property(ri => ri.Quantity)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(ri => ri.UnitPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(ri => ri.TotalPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(ri => ri.Return)
                .WithMany(r => r.Items)
                .HasForeignKey(ri => ri.ReturnId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ri => ri.Item)
                .WithMany()
                .HasForeignKey(ri => ri.ItemId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
