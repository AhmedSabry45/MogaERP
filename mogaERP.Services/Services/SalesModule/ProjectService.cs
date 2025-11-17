using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.SalesModule.Project;
using mogaERP.Domain.Interfaces.SalesModule;

namespace mogaERP.Services.Services.SalesModule;
public class ProjectService(
    IUnitOfWork unitOfWork,
    IFileService fileService,
    ILogger<ProjectService> logger) : IProjectService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IFileService _fileService = fileService;
    private readonly ILogger<ProjectService> _logger = logger;

    public async Task<ApiResponse<string>> CreateProjectAsync(ProjectRequest request, CancellationToken cancellationToken)
    {
        try
        {
            // Validate customer
            if (request.CustomerId.HasValue && !await CustomerExistsAsync(request.CustomerId.Value, cancellationToken))
                return ApiResponse<string>.Failure(new ErrorModel("العميل المحدد غير موجود", AppStatusCode.NotFound));

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            // Upload main image (if any)
            string? imageUrl = await UploadImageAsync(request.Image, "projects");

            // Create project entity
            var project = new Project
            {
                Name = request.Name,
                Description = request.Description,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Budget = request.Budget,
                CustomerId = request.CustomerId,
                ImageUrl = imageUrl,
                Type = request.Type,
                Status = request.Status,
                TeamMembers = await GetTeamMembersAsync(request.TeamMemberIds, cancellationToken)
            };

            await _unitOfWork.Repository<Project>().AddAsync(project, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            // Handle attachments
            await SaveAttachmentsAsync(request.Attachments, project.Id, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess, project.Id.ToString());
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error creating project");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> DeleteProjectAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            var project = await _unitOfWork.Repository<Project>().GetByIdAsync(id, cancellationToken);

            if (project == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            project.IsDeleted = true;
            _unitOfWork.Repository<Project>().Update(project);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
        }
        catch (Exception)
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<PagedResponse<ProjectResponse>>> GetAllProjectsAsync(SearchRequest searchRequest, CancellationToken cancellationToken)
    {
        try
        {
            var spec = new ProjectSpecification(searchRequest);

            var projects = await _unitOfWork.Repository<Project>().ListAsync(spec, cancellationToken);

            var countSpec = new ProjectSpecification(searchRequest);
            countSpec.DisablePagination();
            var totalCount = await _unitOfWork.Repository<Project>().CountBySpecAsync(countSpec, cancellationToken);

            var responses = projects.Select(p => new ProjectResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Budget = p.Budget,
                CustomerId = p.CustomerId,
                CustomerName = p.Customer?.Name,

            }).ToList();

            var pagedResponse = new PagedResponse<ProjectResponse>(responses, totalCount, searchRequest.PageNumber, searchRequest.PageSize);

            return ApiResponse<PagedResponse<ProjectResponse>>.Success(AppErrors.Success, pagedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching projects");
            return ApiResponse<PagedResponse<ProjectResponse>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<ProjectResponse>> GetProjectByIdAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            var spec = new ProjectSpecification(id);

            var project = await _unitOfWork.Repository<Project>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (project == null)
                return ApiResponse<ProjectResponse>.Failure(AppErrors.NotFound);

            var response = new ProjectResponse
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Budget = project.Budget,
                CustomerId = project.CustomerId,
                CustomerName = project.Customer?.Name,
                CreatedById = project.CreatedById,
                CreatedBy = project.CreatedBy?.UserName,
                CreatedOn = project.CreatedOn,
                UpdatedById = project.UpdatedById,
                UpdatedBy = project.UpdatedBy?.UserName,
                UpdatedOn = project.UpdatedOn,
                Status = project.Status,
                Type = project.Type,
                ImageUrl = project.ImageUrl,
                CustomerEmail = project.Customer?.Email,
                CustomerPhone = project.Customer?.PhoneNumber,

                Attachments = project.ProjectAttachments.Count > 0 ? project.ProjectAttachments.Select(a => new ProjectAttachmentResponse
                {
                    Id = a.Id,
                    FileName = a.FileName,
                    FileUrl = a.FileUrl,
                    UploadedOn = a.UploadedOn
                }).ToList() : [],
                TeamMembers = project.TeamMembers.Count > 0 ? project.TeamMembers.Select(tm => new TeamMemberResponse
                {
                    Id = tm.Id,
                    Name = tm.FullName,

                }).ToList() : []
            };

            return ApiResponse<ProjectResponse>.Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching project by id {Id}", id);
            return ApiResponse<ProjectResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> UpdateProjectAsync(int id, ProjectRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var project = await _unitOfWork.Repository<Project>()
                .Query(x => x.Id == id && !x.IsDeleted, false)
                .FirstOrDefaultAsync(cancellationToken);

            if (project == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);


            if (await ProjectNameExistsAsync(request.Name, cancellationToken, id))
                return ApiResponse<string>.Failure(new ErrorModel("اسم المشروع موجود بالفعل", AppStatusCode.Conflict));

            if (request.CustomerId.HasValue && !await CustomerExistsAsync(request.CustomerId.Value, cancellationToken))
                return ApiResponse<string>.Failure(new ErrorModel("العميل المحدد غير موجود", AppStatusCode.NotFound));

            if (project.ImageUrl != null)
            {
                await _fileService.DeleteFileAsync(project.ImageUrl);
                project.ImageUrl = null;
            }

            // Replace old image if new one exists
            if (request.Image != null && request.Image.Length > 0)
            {
                project.ImageUrl = await UploadImageAsync(request.Image, "projects");
            }

            project.Name = request.Name;
            project.Description = request.Description;
            project.StartDate = request.StartDate;
            project.EndDate = request.EndDate;
            project.Budget = request.Budget;
            project.CustomerId = request.CustomerId;
            project.Type = request.Type;
            project.Status = request.Status;

            // Replace attachments
            await ReplaceAttachmentsAsync(project.Id, request.Attachments, cancellationToken);

            // Update team members
            project.TeamMembers = await GetTeamMembersAsync(request.TeamMemberIds, cancellationToken);

            _unitOfWork.Repository<Project>().Update(project);
            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error updating project with id {Id}", id);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }


    // **************************
    // PRIVATE HELPERS
    // **************************
    private async Task<bool> ProjectNameExistsAsync(string name, CancellationToken ct, int? excludeId = null)
        => await _unitOfWork.Repository<Project>()
            .AnyAsync(x => x.Name == name && !x.IsDeleted && (excludeId == null || x.Id != excludeId), ct);

    private async Task<bool> CustomerExistsAsync(int id, CancellationToken ct)
        => await _unitOfWork.Repository<Customer>().AnyAsync(x => x.Id == id, ct);

    private async Task<string?> UploadImageAsync(IFormFile? image, string folder)
        => image != null && image.Length > 0
            ? await _fileService.UploadFileAsync(image, folder)
            : null;

    private async Task<List<Staff>> GetTeamMembersAsync(List<int>? teamMemberIds, CancellationToken ct)
        => teamMemberIds?.Count > 0
            ? await _unitOfWork.Repository<Staff>()
                .Query(x => teamMemberIds.Contains(x.Id) && !x.IsDeleted, false)
                .ToListAsync(ct)
            : new();

    private async Task SaveAttachmentsAsync(List<IFormFile>? attachments, int projectId, CancellationToken ct)
    {
        if (attachments == null || attachments.Count == 0)
            return;

        foreach (var attachment in attachments)
        {
            if (attachment.Length > 0)
            {
                var fileUrl = await _fileService.UploadFileAsync(attachment, "project-attachments");
                await _unitOfWork.Repository<ProjectAttachment>().AddAsync(new ProjectAttachment
                {
                    ProjectId = projectId,
                    FileName = attachment.FileName,
                    FileUrl = fileUrl
                }, ct);
            }
        }
        await _unitOfWork.CompleteAsync(ct);
    }

    private async Task ReplaceAttachmentsAsync(int projectId, List<IFormFile>? newAttachments, CancellationToken ct)
    {
        var existingAttachments = await _unitOfWork.Repository<ProjectAttachment>()
            .Query(x => x.ProjectId == projectId, false)
            .ToListAsync(ct);

        foreach (var attachment in existingAttachments)
        {
            await _fileService.DeleteFileAsync(attachment.FileUrl);
            _unitOfWork.Repository<ProjectAttachment>().Remove(attachment);
        }

        await _unitOfWork.CompleteAsync(ct);
        await SaveAttachmentsAsync(newAttachments, projectId, ct);
    }
}
