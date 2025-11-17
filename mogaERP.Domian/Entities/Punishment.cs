using mogaERP.Domain.Constants;
using mogaERP.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace mogaERP.Domain.Entities;

[Table("Punishments", Schema = SchemaNames.HR)]
public class Punishment : BaseEntity
{

    public int StaffId { get; set; }

    public PunishmentTypes PunishmentType { get; set; }

    public string? DeductionReason { get; set; }

    public decimal? DeductionAmount { get; set; }

    public DateTime? PunishmentDate { get; set; }

    public int? WorkflowStatusId { get; set; }

    public string? Notes { get; set; }

    [ForeignKey(nameof(StaffId))]
    public virtual Staff Staff { get; set; } = null!;
}
