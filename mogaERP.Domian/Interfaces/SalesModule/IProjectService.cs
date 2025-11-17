using mogaERP.Domain.Contracts.SalesModule.Project;

namespace mogaERP.Domain.Interfaces.SalesModule;
public interface IProjectService
{
    Task<ApiResponse<string>> CreateProjectAsync(ProjectRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<PagedResponse<ProjectResponse>>> GetAllProjectsAsync(SearchRequest searchRequest, CancellationToken cancellationToken);
    Task<ApiResponse<ProjectResponse>> GetProjectByIdAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<string>> UpdateProjectAsync(int id, ProjectRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<string>> DeleteProjectAsync(int id, CancellationToken cancellationToken);
}
