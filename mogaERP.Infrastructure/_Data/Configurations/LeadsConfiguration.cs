namespace mogaERP.Infrastructure._Data.Configurations
{
    public class LeadsConfiguration : IEntityTypeConfiguration<Leads>
    {
        public void Configure(EntityTypeBuilder<Leads> builder)
        {
            builder.ToTable("Leads", SchemaNames.CRM);
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Source).HasMaxLength(100);
            builder.Property(l => l.LegalName).HasMaxLength(200);
            builder.Property(l => l.LegalNameAr).HasMaxLength(200);
            builder.Property(l => l.PhoneNumber).HasMaxLength(20);
            builder.Property(l => l.Email).HasMaxLength(150);
            builder.Property(l => l.CompanyName).HasMaxLength(200);
            builder.Property(l => l.Country).HasMaxLength(100);
            builder.Property(l => l.City).HasMaxLength(100);
            builder.Property(l => l.BusinessDomain).HasMaxLength(100);
        }
    }
}
