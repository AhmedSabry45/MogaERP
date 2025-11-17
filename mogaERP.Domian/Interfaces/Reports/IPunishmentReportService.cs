using mogaERP.Domain.Contracts.Reports;

namespace mogaERP.Domain.Interfaces.Reports
{
    public interface IPunishmentReportService
    {
        Task<ApiResponse<List<PunishmentReportDto>>> GetEmployeePunishmentsByNameAsync(
            string employeeName,
            CancellationToken cancellationToken = default
        );
    }
}

