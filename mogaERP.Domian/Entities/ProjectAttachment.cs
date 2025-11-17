namespace mogaERP.Domain.Entities;
public class ProjectAttachment
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public DateTime UploadedOn { get; set; } = DateTime.UtcNow;


    public int ProjectId { get; set; }
    public Project Project { get; set; } = default!;
}
