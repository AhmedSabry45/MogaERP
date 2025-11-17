using System.Runtime.Serialization;

namespace mogaERP.Domain.Enums;
public enum ProjectStatus
{
    [EnumMember(Value = "Not Started")]
    NotStarted,
    [EnumMember(Value = "In Progress")]
    InProgress,
    [EnumMember(Value = "Completed")]
    Completed,
    [EnumMember(Value = "On Hold")]
    OnHold,
    [EnumMember(Value = "Cancelled")]
    Cancelled
}
