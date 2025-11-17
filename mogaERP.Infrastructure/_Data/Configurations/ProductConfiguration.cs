using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Infrastructure._Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", schema: SchemaNames.Manufacturing);

        builder.HasKey(x => x.Id);
        builder.Property(x => x.ProductName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.UnitId).IsRequired();
        builder.HasIndex(i => i.ProductName).IsUnique();
        builder.HasOne(p => p.Item).WithMany().HasForeignKey(p => p.ItemId);
    }
}

public class BillOfMaterialConfiguration : IEntityTypeConfiguration<BillOfMaterial>
{
    public void Configure(EntityTypeBuilder<BillOfMaterial> builder)
    {
        builder.ToTable("BillOfMaterials", schema: SchemaNames.Manufacturing);

        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.BillOfMaterials)
            .HasForeignKey(x => x.ProductId);

        builder.HasOne(x => x.Item)
            .WithMany()
            .HasForeignKey(x => x.ItemId);

        builder.HasOne(x => x.Unit)
            .WithMany()
            .HasForeignKey(x => x.UnitId);

        builder.Property(x => x.Quantity)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
    }
}

