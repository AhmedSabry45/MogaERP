using System.Runtime.Serialization;

namespace mogaERP.Domain.Enums;

public enum PunishmentTypes
{
    [EnumMember(Value = "Warning")]
    Warning, // لفت نظر

    [EnumMember(Value = "Deduction")]
    Deduction // خصم
}
