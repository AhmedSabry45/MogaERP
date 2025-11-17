namespace mogaERP.Domain.Entities;
public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public string? ImageUrl { get; set; }
    public ProjectType Type { get; set; }
    public ProjectStatus Status { get; set; }

    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; } = default!;
    public ICollection<Staff> TeamMembers { get; set; } = new HashSet<Staff>();
    public ICollection<ProjectAttachment> ProjectAttachments { get; set; } = new HashSet<ProjectAttachment>();

    //public ICollection<Domain.Entities.Task> Tasks { get; set; } = new HashSet<Task>();
}
