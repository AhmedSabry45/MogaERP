using System.Runtime.Serialization;

public enum AccountingGuidances
{
    [EnumMember(Value = "الخزينة")]
    Treasury,

    [EnumMember(Value = "التصنيع")]
    Manufacturing,

    [EnumMember(Value = "البنوك")]
    Banks,

    [EnumMember(Value = "المخازن")]
    Stores,

    [EnumMember(Value = "الإيرادات")]
    Revenues,

    [EnumMember(Value = "الاستحقاق")]
    Accrual,

    [EnumMember(Value = "قيد افتتاحي")]
    OpeningEntry,

    [EnumMember(Value = "قيد إقفال")]
    ClosingEntry
}
