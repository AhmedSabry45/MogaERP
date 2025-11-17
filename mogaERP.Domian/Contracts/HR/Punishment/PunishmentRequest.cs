namespace mogaERP.Domain.Contracts.HR.Punishment;

public class PunishmentRequest
{
    public int StaffId { get; set; } 
    public string PunishmentType { get; set; } = null!; 
    public string? DeductionReason { get; set; } 
    public decimal? DeductionAmount { get; set; } 
    public DateTime? PunishmentDate { get; set; } 
    public string? Notes { get; set; }
}
