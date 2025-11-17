using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaERP.Domain.Contracts.CRMModule.Leads;
using mogaERP.Domain.Enums;
using mogaERP.Domain.Interfaces.CRMModule;
using Swashbuckle.AspNetCore.Annotations;

namespace mogaERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeadsController: BaseApiController
    {
        private readonly ILeadService _leadService;
        public LeadsController(ILeadService leadService)
        {
            _leadService = leadService;
        }

        [HttpPost("")]
        public async Task<IActionResult> Create([FromBody] LeadRequest request, CancellationToken cancellationToken)
        {
            var result = await _leadService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAll([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken)
        {
            var result = await _leadService.GetAllAsync(searchRequest, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _leadService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] LeadStatus newStatus, CancellationToken cancellationToken)
        {
            var result = await _leadService.UpdateStatusAsync(id, newStatus, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _leadService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(Summary = "Import leads from Excel file",
                  Description = "Upload Excel file to import multiple leads")]
        public async Task<IActionResult> ImportFromExcel(
    [FromForm] LeadImportRequest request,
    CancellationToken cancellationToken)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("لم يتم رفع الملف");

            using var stream = request.File.OpenReadStream();
            var result = await _leadService.ImportFromExcelAsync(stream, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
