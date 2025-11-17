namespace mogaERP.Infrastructure._Data.Configurations
{
    public class OpportunitiesConfiguration : IEntityTypeConfiguration<Opportunities>
    {
        public void Configure(EntityTypeBuilder<Opportunities> builder)
        {
            builder.ToTable("Opportunities", schema: SchemaNames.CRM);
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Title).IsRequired().HasMaxLength(200);
            builder.Property(o => o.Description).HasMaxLength(1000);
            builder.Property(o => o.EstimatedValue).HasColumnType("decimal(18,2)");

            builder.HasOne(o => o.Lead)
                .WithMany()
                .HasForeignKey(o => o.LeadId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Account)
                .WithMany()
                .HasForeignKey(o => o.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
