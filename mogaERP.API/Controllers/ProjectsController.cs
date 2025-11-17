using mogaERP.Domain.Contracts.SalesModule.Project;
using mogaERP.Domain.Interfaces.SalesModule;

namespace mogaERP.API.Controllers;

public class ProjectsController(IProjectService projectService) : BaseApiController
{
    private readonly IProjectService _projectService = projectService;


    [HttpPost("")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> CreateProject([FromForm] ProjectRequest request, CancellationToken cancellationToken)
    {
        var result = await _projectService.CreateProjectAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("")]
    public async Task<IActionResult> GetAllProjects([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken)
    {
        var result = await _projectService.GetAllProjectsAsync(searchRequest, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProjectById(int id, CancellationToken cancellationToken)
    {
        var result = await _projectService.GetProjectByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(int id, [FromForm] ProjectRequest request, CancellationToken cancellationToken)
    {
        var result = await _projectService.UpdateProjectAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id, CancellationToken cancellationToken)
    {
        var result = await _projectService.DeleteProjectAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
