using mogaERP.Domain.Contracts.AccountingModule.SupplyReceipt;
using mogaERP.Domain.Interfaces.AccountingModule;

namespace mogaERP.API.Controllers;

public class SupplyReceiptsController(ISupplyReceiptService supplyReceiptService) : BaseApiController
{
    private readonly ISupplyReceiptService _supplyReceiptService = supplyReceiptService;

    [HttpPost("")]
    public async Task<IActionResult> CreateSupplyReceiptAsync([FromBody] SupplyReceiptRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _supplyReceiptService.CreateSupplyReceiptAsync(request, cancellationToken);

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetSupplyReceiptByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _supplyReceiptService.GetSupplyReceiptByIdAsync(id, cancellationToken);

        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateSupplyReceiptAsync(int id, [FromBody] SupplyReceiptRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _supplyReceiptService.UpdateSupplyReceiptAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSupplyReceiptAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await _supplyReceiptService.DeleteSupplyReceiptAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpGet("")]
    public async Task<IActionResult> GetAllAsync([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken = default)
    {
        var result = await _supplyReceiptService.GetAllAsync(searchRequest, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
