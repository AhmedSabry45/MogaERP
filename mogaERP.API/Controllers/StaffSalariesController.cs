using mogaERP.Domain.Entities;
using mogaERP.Domain.Interfaces.HR_Module;
using System.Data;

namespace mogaERP.API.Controllers;
public class StaffSalariesController(IStaffSalariesService staffSalariesService) : BaseApiController
{
    private readonly IStaffSalariesService _staffSalariesService = staffSalariesService;

    [HttpGet("CalculateStaffSalaries")]
    public async Task<ApiResponse<List<EmployeeSalary>>> CalculateStaffSalaries(DateTime Date, CancellationToken cancellationToken)
    {
        var results = await _staffSalariesService.CalculateStaffSalaries(Date, cancellationToken);
        return results;
    }

    [HttpPost("AddStaffSalaries")]
    public async Task<ApiResponse<bool>> AddStaffSalaries(List<EmployeeSalary> Salaries, CancellationToken cancellationToken)
    {
        var results = await _staffSalariesService.AddStaffSalaries(Salaries, cancellationToken);
        return results;
    }

    [HttpPost("GetAllStaffSalaries")]
    public async Task<ApiResponse<DataTable>> GetAllStaffSalariesAsync(SearchRequest filter)
    {
        var results = await _staffSalariesService.GetAllStaffSalariesAsync(filter);
        return results;
    }
}
