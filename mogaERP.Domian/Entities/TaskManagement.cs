namespace mogaERP.Domain.Entities
{
    public class TaskManagement : BaseEntity
    {
        public int Id { get; set; }

        public string TaskNumber { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public string Priority { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<string>? TextResults { get; set; }
        public List<DateTime>? ResultDates { get; set; }
        public List<string>? ResultUsers { get; set; }

        public string? FileResultName { get; set; }   
        public string? FileResultPath { get; set; }

        public ICollection<TaskAttachment> TaskAttachments { get; set; } = new HashSet<TaskAttachment>();

        public ICollection<Staff> AssignedStaff { get; set; } = new HashSet<Staff>();

        public bool? IsRedirected { get; set; } = false;



    }
}
