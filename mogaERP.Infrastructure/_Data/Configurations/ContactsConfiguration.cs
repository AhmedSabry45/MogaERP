namespace mogaERP.Infrastructure._Data.Configurations
{
    public class ContactsConfiguration : IEntityTypeConfiguration<Contacts>
    {
        public void Configure(EntityTypeBuilder<Contacts> builder)
        {
            builder.ToTable("Contacts", schema: SchemaNames.CRM);
            builder.HasKey(c => c.Id);

            builder.Property(c => c.FullName).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Email).HasMaxLength(150);
            builder.Property(c => c.PhoneNumber).HasMaxLength(20);
            builder.Property(c => c.Position).HasMaxLength(100);
            builder.Property(c => c.Department).HasMaxLength(100);

            builder.HasOne(c => c.Account)
                .WithMany()
                .HasForeignKey(c => c.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Lead)
                .WithMany()
                .HasForeignKey(c => c.LeadId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
