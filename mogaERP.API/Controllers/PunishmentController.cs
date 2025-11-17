using Microsoft.AspNetCore.Mvc;
using mogaERP.Domain.Contracts.HR.Punishment;
using mogaERP.Domain.Interfaces.HR_Module;

namespace mogaERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PunishmentController(IPunishmentService punishmentService) : BaseApiController
{
    private readonly IPunishmentService _punishmentService = punishmentService;

    [HttpPost]
    public async Task<IActionResult> CreatePunishment([FromForm] PunishmentRequest request, CancellationToken cancellationToken)
    {
        var result = await _punishmentService.CreateAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePunishment(int id, [FromForm] PunishmentRequest request, CancellationToken cancellationToken)
    {
        var result = await _punishmentService.UpdateAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPunishmentById(int id, CancellationToken cancellationToken)
    {
        var result = await _punishmentService.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPunishments([FromQuery] SearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _punishmentService.GetAllAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePunishment(int id, CancellationToken cancellationToken)
    {
        var result = await _punishmentService.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
