using Microsoft.AspNetCore.Mvc;
using mogaERP.Domain.Contracts.SettingsModule;
using mogaERP.Domain.Interfaces.SettingsModule;

namespace mogaERP.API.Controllers;

public class TaxesController(ITaxServices taxServices) : BaseApiController
{
    private readonly ITaxServices _taxServices = taxServices;

    [HttpPost]
    public async Task<IActionResult> CreateTax([FromBody] TaxRequest request, CancellationToken cancellationToken)
    {
        var result = await _taxServices.CreateAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTaxes([FromQuery] SearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _taxServices.GetAllAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTaxById(int id, CancellationToken cancellationToken)
    {
        var result = await _taxServices.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTax(int id, [FromBody] TaxRequest request, CancellationToken cancellationToken)
    {
        var result = await _taxServices.UpdateAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTax(int id, CancellationToken cancellationToken)
    {
        var result = await _taxServices.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
