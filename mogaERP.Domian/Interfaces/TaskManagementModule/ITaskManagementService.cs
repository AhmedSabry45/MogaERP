using Microsoft.AspNetCore.Http;
using mogaERP.Domain.Contracts.TaskManagementModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.TaskManagementModule
{
    public interface ITaskManagementService
    {
        Task<ApiResponse<string>> CreateAsync(TaskManagementRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<TaskManagementResponse>>> GetAllAsync(SearchRequest search, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateTaskStatusAsync(int taskId, CancellationToken cancellationToken = default);

        Task<ApiResponse<TaskManagementResponse>> GetByIdAsync(int taskId, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int taskId, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> GetCurrentUserJobLevelAsync(CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UpdateAsync(int taskId, TaskManagementRequest request, CancellationToken cancellationToken = default);


        Task<ApiResponse<string>> AddTaskResultAsync(int taskId, List<string>? textResults, IFormFile? fileResult, CancellationToken cancellationToken = default);

    }
}

