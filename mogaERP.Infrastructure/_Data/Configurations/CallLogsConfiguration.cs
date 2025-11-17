namespace mogaERP.Infrastructure._Data.Configurations
{
    public class CallLogsConfiguration : IEntityTypeConfiguration<CallLogs>
    {
        public void Configure(EntityTypeBuilder<CallLogs> builder)
        {
            builder.ToTable("CallLogs", schema: SchemaNames.CRM);
            builder.HasKey(c => c.Id);

            builder.Property(c => c.CallType).HasMaxLength(50);
            builder.Property(c => c.CallStatus).HasMaxLength(50);
            builder.Property(c => c.Notes).HasMaxLength(500);
        }
    }
}
