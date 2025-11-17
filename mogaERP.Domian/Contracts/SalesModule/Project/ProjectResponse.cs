using mogaERP.Domain.Contracts.Common;

namespace mogaERP.Domain.Contracts.SalesModule.Project;
public class ProjectResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public string? CustomerEmail { get; set; }
    public string? ImageUrl { get; set; }
    public ProjectType Type { get; set; }
    public ProjectStatus Status { get; set; }

    public List<TeamMemberResponse>? TeamMembers { get; set; } = [];
    public List<ProjectAttachmentResponse>? Attachments { get; set; } = [];
}

public class TeamMemberResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ProjectAttachmentResponse
{
    public int Id { get; set; }
    public string FileName { get; set; }
    public string FileUrl { get; set; }
    public DateTime UploadedOn { get; set; }
}