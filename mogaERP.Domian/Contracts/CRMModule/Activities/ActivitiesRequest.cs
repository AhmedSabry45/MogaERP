using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Activities
{
    public class CallActivityRequest
    {
        public string Subject { get; set; } = string.Empty;
        public string CallType { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public int DurationInSeconds { get; set; }
        public string? Notes { get; set; }

        public int? RelatedToId { get; set; }
        public string RelatedToType { get; set; } = string.Empty;
        public int? AssignedToId { get; set; }
        public string? Outcome { get; set; }
    }

    public class CallActivityResponse
    {
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string CallType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Outcome { get; set; }
        public int DurationInSeconds { get; set; }
        public string? Notes { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public string? RelatedToType { get; set; }
        public int? RelatedToId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class MeetingActivityRequest
    {
        public string Subject { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int? RelatedToId { get; set; }
        public string RelatedToType { get; set; } = string.Empty;
        public List<int>? AttendeeIds { get; set; } = new List<int>();
        public int AssignedToId { get; set; }
    }
    public class MeetingActivityResponse
    {
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }

        public string? AssignedToName { get; set; }
        public string? RelatedToType { get; set; }
        public int? RelatedToId { get; set; }
        public List<AttendeeDto> Attendees { get; set; } = new();
    }
    public class AttendeeDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? AvatarPath { get; set; }
    }

    public class FollowUpActivityRequest
    {
        public string Subject { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime FollowUpDate { get; set; }
        public string? NextAction { get; set; }

        public Outcome? Outcome { get; set; }

        public int? RelatedToId { get; set; }
        public string RelatedToType { get; set; } = string.Empty;
        public string? AssignedToId { get; set; }

        public string? CustomerName { get; set; }

        public string? CustomerPhone { get; set; }
    }
    public class FollowUpActivityResponse
    {
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty; 
        public string Status { get; set; } = string.Empty;
        public string? Outcome { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime FollowUpDate { get; set; }
        public string? NextAction { get; set; }
        public string? Description { get; set; }

        public int AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
        public string? RelatedToType { get; set; }
        public int? RelatedToId { get; set; }
        public string? RelatedName { get; set; }
        public string? RelatedPhone { get; set; }

        public bool? IsDeleted { get; set; }

        public string? CustomerName { get; set; }

        public string? CustomerPhone { get; set; }
    }
}
