namespace mogaERP.Infrastructure._Data.Configurations
{
    // Using TCP strategy for Activity inheritance
    public class ActivityConfiguration : IEntityTypeConfiguration<ActivityBase>,
                                         IEntityTypeConfiguration<CallActivity>,
                                         IEntityTypeConfiguration<MeetingActivity>,
                                         IEntityTypeConfiguration<FollowUpActivity>
    {
        public void Configure(EntityTypeBuilder<ActivityBase> builder)
        {
            builder.UseTpcMappingStrategy();
            builder.Property(a => a.Subject).HasMaxLength(200);
            builder.Property(a => a.Description).HasMaxLength(1000);
            builder.Property(a => a.RelatedToType).HasMaxLength(100);
        }

        public void Configure(EntityTypeBuilder<CallActivity> builder)
        {
            builder.ToTable("CallActivities", schema: SchemaNames.CRM);
            builder.Property(c => c.Notes).HasMaxLength(500);
        }

        public void Configure(EntityTypeBuilder<MeetingActivity> builder)
        {
            builder.ToTable("MeetingActivities", schema: SchemaNames.CRM);
            builder.Property(m => m.Location).HasMaxLength(200);
            builder.HasMany(m => m.Attendees).WithMany(s => s.Meetings).UsingEntity(j => j.ToTable("MeetingAttendees", schema: SchemaNames.CRM));
        }

        public void Configure(EntityTypeBuilder<FollowUpActivity> builder)
        {
            builder.ToTable("FollowUpActivities", schema: SchemaNames.CRM);
            builder.Property(f => f.NextAction).HasMaxLength(300);
        }
    }
}
