using mogaERP.Domain.Contracts.SalesModule.SalesReturns;
using mogaERP.Domain.Interfaces.SalesModule;

namespace mogaERP.API.Controllers;

public class SalesReturnsController(ISalesReturnService salesReturnService) : BaseApiController
{
    private readonly ISalesReturnService _salesReturnService = salesReturnService;

    [HttpPost]
    public async Task<IActionResult> CreateSalesReturn([FromBody] SalesReturnRequest request, CancellationToken cancellationToken)
    {
        var result = await _salesReturnService.CreateAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllSalesReturns([FromQuery] SearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _salesReturnService.GetAllAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetSalesReturnById(int id, CancellationToken cancellationToken)
    {
        var result = await _salesReturnService.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateSalesReturn(int id, [FromBody] SalesReturnRequest request, CancellationToken cancellationToken)
    {
        var result = await _salesReturnService.UpdateAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSalesReturn(int id, CancellationToken cancellationToken)
    {
        var result = await _salesReturnService.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
