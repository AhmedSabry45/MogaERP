namespace mogaERP.Infrastructure._Data.Configurations
{
    public class AccountsConfiguration : IEntityTypeConfiguration<Accounts>
    {
        public void Configure(EntityTypeBuilder<Accounts> builder)
        {
            builder.ToTable("Accounts", schema: SchemaNames.CRM);
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Email)
                .HasMaxLength(150);

            builder.Property(a => a.CompanyName)
                .HasMaxLength(200);

            builder.Property(a => a.PhoneNumber)
                .HasMaxLength(20);

            builder.Property(a => a.Country)
                .HasMaxLength(100);

            builder.Property(a => a.Industry)
                .HasMaxLength(150);

            builder.HasOne(a => a.Lead)
                .WithMany(l => l.Accounts)
                .HasForeignKey(a => a.LeadId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
