using mogaERP.Domain.Contracts.AccountingModule.DispensePermission;
using mogaERP.Domain.Interfaces.AccountingModule;

namespace mogaERP.API.Controllers;

public class DispensePermissionsController(IDispensePermissionService dispensePermissionService) : BaseApiController
{
    private readonly IDispensePermissionService _dispensePermissionService = dispensePermissionService;

    [HttpPost("")]
    public async Task<IActionResult> Create([FromBody] DispensePermissionRequest request, CancellationToken cancellationToken)
    {
        var result = await _dispensePermissionService.CreateAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("")]
    public async Task<IActionResult> GetAll([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken)
    {
        var result = await _dispensePermissionService.GetAllAsync(searchRequest, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _dispensePermissionService.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] DispensePermissionRequest request, CancellationToken cancellationToken)
    {
        var result = await _dispensePermissionService.UpdateAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _dispensePermissionService.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
