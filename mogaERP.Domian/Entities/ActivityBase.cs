using System;
using System.Collections.Generic;
using mogaERP.Domain.Enums;

namespace mogaERP.Domain.Entities
{
    public abstract class ActivityBase : BaseEntity
    {
        public string Subject { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? RelatedToId { get; set; }
        public string RelatedToType { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ActivityStatus Status { get; set; } = ActivityStatus.Scheduled;
        public Outcome? Outcome { get; set; }
        public int? AssignedToId { get; set; }
        public Staff? AssignedTo { get; set; }
    }
    public class CallActivity : ActivityBase
    {
        public CallType CallType { get; set; }
        public int DurationInSeconds { get; set; }
        public string? Notes { get; set; }
    }
    public class MeetingActivity : ActivityBase
    {
        public string Location { get; set; } = string.Empty;
        public ICollection<Staff> Attendees { get; set; } = new List<Staff>();
    }
    public class FollowUpActivity : ActivityBase
    {
        public DateTime FollowUpDate { get; set; }
        public string? NextAction { get; set; }

        public string? CustomerName { get; set; }

        public string? CustomerPhone { get; set; }
    }
}
