using mogaERP.Domain.Contracts.AccountingModule.AccountingGuidance;
using mogaERP.Domain.Interfaces.AccountingModule;

namespace mogaERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountingGuidanceController : BaseApiController
{
    private readonly IAccountingGuidanceService _accountingGuidanceService;

    public AccountingGuidanceController(IAccountingGuidanceService accountingGuidanceService)
    {
        _accountingGuidanceService = accountingGuidanceService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AccountingGuidanceRequest request, CancellationToken cancellationToken)
    {
        var result = await _accountingGuidanceService.CreateAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken)
    {
        var result = await _accountingGuidanceService.GetAllAsync(searchRequest, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _accountingGuidanceService.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AccountingGuidanceRequest request, CancellationToken cancellationToken)
    {
        var result = await _accountingGuidanceService.UpdateAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _accountingGuidanceService.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
