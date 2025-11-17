namespace mogaERP.Infrastructure._Data.Configurations
{
    public class CallCenterSettingsConfiguration : IEntityTypeConfiguration<CallCenterSettings>
    {
        public void Configure(EntityTypeBuilder<CallCenterSettings> builder)
        {
            builder.ToTable("CallCenterSettings", schema: SchemaNames.CRM);
            builder.HasKey(c => c.Id);

            builder.Property(c => c.IVRIntegrationUrl).HasMaxLength(300);
            builder.Property(c => c.TimeZone).HasMaxLength(100);
            builder.Property(c => c.WorkingHours).HasMaxLength(100);

            builder.HasOne(c => c.DefaultCallQueue)
                .WithMany()
                .HasForeignKey(c => c.DefaultCallQueueId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
