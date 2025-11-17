namespace mogaERP.Infrastructure._Data.Configurations
{
    public class TicketsConfiguration : IEntityTypeConfiguration<Tickets>
    {
        public void Configure(EntityTypeBuilder<Tickets> builder)
        {
            builder.ToTable("Tickets", schema: SchemaNames.CRM);
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Subject).IsRequired().HasMaxLength(200);
            builder.Property(t => t.Description).HasMaxLength(1000);
        }
    }

}
