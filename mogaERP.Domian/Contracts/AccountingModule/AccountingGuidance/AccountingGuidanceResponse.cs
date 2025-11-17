using mogaERP.Domain.Contracts.Common;

namespace mogaERP.Domain.Contracts.AccountingModule.AccountingGuidance;
public class AccountingGuidanceResponse : AuditResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
}
