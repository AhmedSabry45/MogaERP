namespace mogaERP.Infrastructure._Data.Configurations
{
    public class CallQueueConfiguration : IEntityTypeConfiguration<CallQueue>
    {
        public void Configure(EntityTypeBuilder<CallQueue> builder)
        {
            builder.ToTable("CallQueues", schema: SchemaNames.CRM);
            builder.HasKey(c => c.Id);

            builder.Property(c => c.QueueName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Description)
                .HasMaxLength(300);
        }
    }
}
