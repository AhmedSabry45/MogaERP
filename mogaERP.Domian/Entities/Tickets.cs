namespace mogaERP.Domain.Entities
{
    public class Tickets : BaseEntity
    {
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public TicketPriority Priority { get; set; } = TicketPriority.Normal;

        public int? AccountId { get; set; }
        public Accounts? Account { get; set; }

        public int? ContactId { get; set; }
        public Contacts? Contact { get; set; }

        public ICollection<TicketMessages> Messages { get; set; } = new HashSet<TicketMessages>();
    }

    public class TicketMessages : BaseEntity
    {
        public int TicketId { get; set; }
        public Tickets Ticket { get; set; }

        public string? SenderId { get; set; }
        public ApplicationUser? Sender { get; set; }

        public string Message { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsFromCustomer { get; set; }
    }
}
