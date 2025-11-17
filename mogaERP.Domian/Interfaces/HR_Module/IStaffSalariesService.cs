using mogaERP.Domain.Entities;
using System.Data;

namespace mogaERP.Domain.Interfaces.HR_Module;
public interface IStaffSalariesService
{
    Task<ApiResponse<List<EmployeeSalary>>> CalculateStaffSalaries(DateTime Date, CancellationToken cancellationToken);
    Task<ApiResponse<bool>> AddStaffSalaries(List<EmployeeSalary> Salaries, CancellationToken cancellationToken);
    Task<ApiResponse<DataTable>> GetAllStaffSalariesAsync(SearchRequest filter);
}
