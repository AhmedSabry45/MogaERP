using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.TaskManagementModule;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Interfaces.TaskManagementModule;
using mogaERP.Services.Services.HR_Module;
using mogaERP.Services.Services.TaskMangementModule;

namespace mogaERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class TaskManagementController(ITaskManagementService taskManagementService ): BaseApiController
    {
        private readonly ITaskManagementService _taskManagementService = taskManagementService;

        [HttpPost("")]
        public async Task<IActionResult> CreateAsync([FromForm] TaskManagementRequest request, CancellationToken cancellationToken = default)
        {

            var result = await _taskManagementService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAllAsync([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken = default)
        {
            var result = await _taskManagementService.GetAllAsync(searchRequest, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpPut("UpdateStatus/{taskId}")]
        public async Task<IActionResult> UpdateStatus(int taskId, CancellationToken cancellationToken)
        {
            var result = await _taskManagementService.UpdateTaskStatusAsync(taskId, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{taskId}")]
        public async Task<IActionResult> GetByIdAsync(int taskId, CancellationToken cancellationToken = default)
        {
            var result = await _taskManagementService.GetByIdAsync(taskId, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("{taskId}")]
        public async Task<IActionResult> UpdateAsync(
            int taskId,
            [FromForm] TaskManagementRequest request,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
                return BadRequest(new { isSuccess = false, message = "Request body فارغ" });

            var result = await _taskManagementService.UpdateAsync(taskId, request, cancellationToken);

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }


        [HttpDelete("{taskId}")]
        public async Task<IActionResult> DeleteAsync(int taskId, CancellationToken cancellationToken = default)
        {
            var result = await _taskManagementService.DeleteAsync(taskId, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("GetCurrentUserJobLevel")]
        public async Task<IActionResult> GetCurrentUserJobLevel(CancellationToken cancellationToken = default)
        {
            var result = await _taskManagementService.GetCurrentUserJobLevelAsync(cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
        [HttpPost("{taskId}/AddResult")]
        public async Task<IActionResult> AddTaskResultAsync(
            int taskId,
            [FromForm] TaskResultRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await _taskManagementService.AddTaskResultAsync(
                taskId,
                request.TextResults, 
                request.FileResult,
                cancellationToken
            );

            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }



        [HttpGet("taskResults/{fileName}")]
        public IActionResult GetTaskResultFile(string fileName)
        {
            try
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "taskResults");
                var filePath = Path.Combine(uploadsFolder, Path.GetFileName(fileName));

                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found");
                }

                var mimeType = fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
                    ? "application/pdf"
                    : "application/octet-stream";

                    return PhysicalFile(filePath, mimeType, fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }




    }
}
