using System.Runtime.Serialization;

namespace mogaERP.Domain.Enums;

public enum AccountTypes
{
    [EnumMember(Value = "قائمة مركز مالي")]
    ListFinancialCenters,

    [EnumMember(Value = "حساب أرباح وخسائر")]
    ProfitLossAccount,
}
