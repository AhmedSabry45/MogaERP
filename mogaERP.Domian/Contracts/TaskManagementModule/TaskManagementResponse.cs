using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.TaskManagementModule
{
    public class TaskManagementResponse
    {
        public int Id { get; set; }

        public string TaskNumber { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public string Priority { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<string>? TextResults { get; set; } = new();
        public List<DateTime>? ResultDates { get; set; } = new();
        public List<string>? ResultUsers { get; set; } = new();
        public string? FileResultName { get; set; }
        public string? FileResultPath { get; set; }

        public List<TaskAttachmentResponse> Files { get; set; } = new();

        public List<AssigneeResponse> Assignees { get; set; } = new List<AssigneeResponse>();

        public bool? IsDeleted { get; set; }

        public bool? IsRedirected { get; set; }

    }
    public class TaskAttachmentResponse
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
    }

    public class AssigneeResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }

        public string? AvatarPath { get; set; }
    }
}
