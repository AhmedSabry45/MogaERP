using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Infrastructure._Data.Configurations;

public class ManufacturingOrderConfiguration : IEntityTypeConfiguration<ManufacturingOrder>
{
    public void Configure(EntityTypeBuilder<ManufacturingOrder> builder)
    {
        builder.ToTable("ManufacturingOrders", schema: SchemaNames.Manufacturing);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Quantity)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(x => x.IsUrgent)
               .HasDefaultValue(false);

        builder.Property(x => x.OrderStatus)
               .IsRequired();

        builder.HasOne(x => x.Product)
               .WithMany()
               .HasForeignKey(x => x.ProductId);

        builder.HasOne(x => x.DailyRestriction)
               .WithMany()
               .HasForeignKey(x => x.DailyRestrictionId)
               .IsRequired(false);

        builder.HasMany(x => x.ManufacturingOrderItems)
               .WithOne(x => x.ManufacturingOrder)
               .HasForeignKey(x => x.ManufacturingOrderId);
    }
}

public class ManufacturingOrderItemConfiguration : IEntityTypeConfiguration<ManufacturingOrderItem>
{
    public void Configure(EntityTypeBuilder<ManufacturingOrderItem> builder)
    {
        builder.ToTable("ManufacturingOrderItems", schema: SchemaNames.Manufacturing);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.QuantityRequired)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(x => x.LossPercentage)
               .HasColumnType("decimal(5,2)");

        builder.HasOne(x => x.Item)
               .WithMany()
               .HasForeignKey(x => x.ItemId);

        builder.HasOne(x => x.Unit)
               .WithMany()
               .HasForeignKey(x => x.UnitId);
    }
}