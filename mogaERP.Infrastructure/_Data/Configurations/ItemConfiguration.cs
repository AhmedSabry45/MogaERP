using mogaERP.Domain.Contracts.InventoryModule.MaterialIssues;

namespace mogaERP.Infrastructure._Data.Configurations;
public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Items", SchemaNames.Inventory);

        builder.Property(i => i.Name)
               .IsRequired()
               .HasMaxLength(200);
        builder.HasIndex(i => i.Name).IsUnique();
        builder.HasMany(i => i.Batches)
              .WithOne(b => b.Item)
              .HasForeignKey(b => b.ItemId);
    }
}
public class ItemBatchConfiguration : IEntityTypeConfiguration<ItemBatch>
{
    public void Configure(EntityTypeBuilder<ItemBatch> builder)
    {
        builder.ToTable("ItemBatches", SchemaNames.Inventory);
        builder.Property(b => b.UnitCost).HasPrecision(18, 4);
        builder.Property(b => b.Quantity).HasPrecision(18, 4);
        builder.Property(b => b.RemainingQuantity).HasPrecision(18, 4);
    }
}

public class MaterialIssueBatchConfiguration : IEntityTypeConfiguration<MaterialIssueBatch>
{
    public void Configure(EntityTypeBuilder<MaterialIssueBatch> builder)
    {
        builder.ToTable("MaterialIssueBatches", SchemaNames.Inventory);
        builder.HasOne(mib => mib.MaterialIssueItem)
               .WithMany(mi => mi.Batches)
               .HasForeignKey(mib => mib.MaterialIssueItemId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(mib => mib.ItemBatch)
               .WithMany()
               .HasForeignKey(mib => mib.ItemBatchId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(b => b.Quantity).HasPrecision(18, 4);
        builder.Property(b => b.UnitCost).HasPrecision(18, 4);
    }
}