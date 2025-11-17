using mogaERP.Domain.Contracts.Common;

namespace mogaERP.Domain.Contracts.HR.Punishment;

public class PunishmentResponse : AuditResponse
{
    public int Id { get; set; }
    public int StaffId { get; set; }
    public string PunishmentType { get; set; } = null!;
    public string? DeductionReason { get; set; }
    public decimal? DeductionAmount { get; set; }
    public DateTime? PunishmentDate { get; set; }
    public string? Notes { get; set; }
    public string? StaffName { get; set; }

    public bool? IsDeleted { get; set; }
}
