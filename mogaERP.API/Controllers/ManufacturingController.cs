using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaERP.Domain.Contracts.ManufacturingModule;
using mogaERP.Domain.Enums;
using mogaERP.Domain.Interfaces.ManufacturingModule;

namespace mogaERP.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ManufacturingController : ControllerBase
{
    private readonly IManufacturingOrderService _manufacturingOrderService;

    public ManufacturingController(IManufacturingOrderService manufacturingOrderService)
    {
        _manufacturingOrderService = manufacturingOrderService;
    }

    [HttpGet("GetItemStoreBalance")]
    public async Task<IActionResult> GetItemStoreBalance(int itemId, int storeId)
    {
        var result = await _manufacturingOrderService.GetItemStoreBalanceAsync(itemId, storeId);
        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _manufacturingOrderService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchRequest request)
    {
        var result = await _manufacturingOrderService.GetAllAsync(request);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ManufacturingOrderRequest request)
    {
        var result = await _manufacturingOrderService.CreateAsync(request);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ManufacturingOrderRequest request)
    {
        var result = await _manufacturingOrderService.UpdateAsync(id, request);
        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPut("UpdateStatus/{id}")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        if (!Enum.TryParse<ManufacturingOrderStatus>(dto.Status, true, out var newStatus))
            return BadRequest("Invalid status value");

        var result = await _manufacturingOrderService.UpdateStatusAsync(id, newStatus);

        if (!result.IsSuccess)
            return BadRequest(result);

        return Ok(result);
    }
    [HttpGet("All-Operations")]
    public async Task<IActionResult> GetAllOrders([FromQuery] SearchRequest request, CancellationToken cancellationToken)
    {
        request ??= new SearchRequest
        {
            PageNumber = 1,
            PageSize = 10,
            SearchTerm = string.Empty,
            SortBy = "PlannedStartDate",
            SortDescending = true
        };

        var response = await _manufacturingOrderService.GetAllOrdersWithProgressAsync(request, cancellationToken);

        if (!response.IsSuccess)
            return BadRequest(response);

        return Ok(response.Result);
    }


    [HttpPost("{orderId}/CompleteOperation/{operationId}")]
    public async Task<IActionResult> CompleteOperation(
        int orderId,
        int operationId,
        [FromBody] CompleteOperationRequest? request,
        CancellationToken cancellationToken)
    {
        var response = await _manufacturingOrderService
            .CompleteOperationAsync(orderId, operationId, request, cancellationToken);

        if (!response.IsSuccess)
            return BadRequest(response);

        return Ok(response);
    }
}
