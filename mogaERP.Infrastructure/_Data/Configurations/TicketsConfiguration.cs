namespace mogaERP.Infrastructure._Data.Configurations;

public class TicketsConfiguration : IEntityTypeConfiguration<Tickets>
{
    public void Configure(EntityTypeBuilder<Tickets> builder)
    {
        builder.ToTable("Tickets", schema: SchemaNames.CRM);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Subject)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Priority)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasOne(x => x.Account)
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Contact)
            .WithMany()
            .HasForeignKey(x => x.ContactId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Messages)
            .WithOne(x => x.Ticket)
            .HasForeignKey(x => x.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.Status);

        builder.HasIndex(x => x.Priority);

        builder.HasIndex(x => x.AccountId);

        builder.HasIndex(x => x.ContactId);

        builder.HasIndex(x => new { x.Status, x.Priority });

        builder.HasIndex(x => new { x.AccountId, x.Status });
    }
}

public class TicketMessagesConfiguration : IEntityTypeConfiguration<TicketMessages>
{
    public void Configure(EntityTypeBuilder<TicketMessages> builder)
    {
        builder.ToTable("TicketMessages", schema: SchemaNames.CRM);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Message)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(x => x.SentAt)
            .IsRequired();

        builder.Property(x => x.IsFromCustomer)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne(x => x.Ticket)
                   .WithMany(x => x.Messages)
                   .HasForeignKey(x => x.TicketId)
                   .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Sender)
            .WithMany()
            .HasForeignKey(x => x.SenderId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);


        builder.HasIndex(x => x.TicketId);

        builder.HasIndex(x => x.SenderId);

        builder.HasIndex(x => x.SentAt)
            .IsDescending(true);

        builder.HasIndex(x => x.IsFromCustomer);

        builder.HasIndex(x => new { x.TicketId, x.SentAt })
            .IsDescending(false, true);

        builder.HasIndex(x => new { x.TicketId, x.SentAt })
            .IsDescending(false, true)
            .HasDatabaseName("IX_TicketMessages_TicketId_SentAt_Desc");
    }
}