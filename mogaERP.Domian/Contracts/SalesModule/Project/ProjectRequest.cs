using Microsoft.AspNetCore.Http;

namespace mogaERP.Domain.Contracts.SalesModule.Project;
public class ProjectRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public int? CustomerId { get; set; }
    public IFormFile? Image { get; set; }
    public ProjectType Type { get; set; }
    public ProjectStatus Status { get; set; }

    public List<int> TeamMemberIds { get; set; } = [];
    public List<IFormFile> Attachments { get; set; } = [];
}
