using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.TaskManagementModule;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Interfaces.Notifications;
using mogaERP.Domain.Interfaces.TaskManagementModule;
using System.Security.Claims;

namespace mogaERP.Services.Services.TaskMangementModule
{
    public class TaskManagementService(IUnitOfWork unitOfWork, ILogger<TaskManagementService> logger,
    UserManager<ApplicationUser> userManager,
    IHttpContextAccessor httpContextAccessor,
    INotificationService notificationService) : ITaskManagementService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<TaskManagementService> _logger = logger;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly INotificationService _notificationService = notificationService;

        public async Task<ApiResponse<string>> CreateAsync(TaskManagementRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Status))
                    return ApiResponse<string>.Failure(new ErrorModel("Status is required.", AppStatusCode.Failed));

                if (string.IsNullOrWhiteSpace(request.Priority))
                    return ApiResponse<string>.Failure(new ErrorModel("Priority is required.", AppStatusCode.Failed));

                if (request.EndDate.Date < request.StartDate.Date)
                    return ApiResponse<string>.Failure(new ErrorModel("End date cannot be before start date.", AppStatusCode.Failed));

                var taskManagement = new TaskManagement
                {
                    TaskNumber = GenerateTaskNumber(),
                    Title = request.Title,
                    Description = request.Description,
                    Status = request.Status,
                    Priority = request.Priority,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    IsRedirected = request.IsRedirected
                };
                _logger.LogInformation("Start creating task...");
                if (request.Files != null && request.Files.Any())
                {
                    _logger.LogInformation("Uploading files...");
                    string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);


                    foreach (var file in request.Files)
                    {
                        string fileName = $"{Guid.NewGuid()}_{file.FileName}";
                        string filePath = Path.Combine(uploadPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                            await file.CopyToAsync(stream, cancellationToken);

                        taskManagement.TaskAttachments.Add(new TaskAttachment
                        {
                            FileName = file.FileName,
                            FilePath = $"/uploads/{fileName}",
                            FileType = file.ContentType
                        });
                    }
                }

                await _unitOfWork.Repository<TaskManagement>().AddAsync(taskManagement, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                if (request.AssigneeIds != null && request.AssigneeIds.Any())
                {

                    var staffList = await _unitOfWork.Repository<Staff>()
                        .Query(s => request.AssigneeIds.Contains(s.Id), false)
                        .ToListAsync(cancellationToken);

                    foreach (var staff in staffList)
                        taskManagement.AssignedStaff.Add(staff);


                }


                _unitOfWork.Repository<TaskManagement>().Update(taskManagement);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // send notification to assigned users
                await SendAssignedUsersNotificationAsync(taskManagement.Id, "created", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, taskManagement.Id.ToString());
            }
            catch (Exception ex)
            {

                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }
        private string GenerateTaskNumber()
        {
            string prefix = "TM";
            string year = DateTime.Now.Year.ToString();
            int lastId = _unitOfWork.Repository<TaskManagement>()
                           .Query(x => x.StartDate.Year == DateTime.Now.Year)
                           .OrderByDescending(x => x.Id)
                           .Select(x => x.Id)
                           .FirstOrDefault();
            int nextId = lastId + 1;
            return $"{prefix}-{year}-{nextId:D5}";
        }


        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var task = await _unitOfWork.Repository<TaskManagement>().GetByIdAsync(id, cancellationToken);

                if (task == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                task.IsDeleted = !task.IsDeleted;
                _unitOfWork.Repository<TaskManagement>().Update(task);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var message = task.IsDeleted
                    ? AppErrors.DeleteSuccess.Message
                    : "تم استعادة المهمة بنجاح";

                return ApiResponse<string>.Success(new ErrorModel(message, AppStatusCode.Success));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting/restoring TaskManagement {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<TaskManagementResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var task = await _unitOfWork.Repository<TaskManagement>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .Include(x => x.TaskAttachments)
                    .Include(x => x.AssignedStaff)
                    .FirstOrDefaultAsync(cancellationToken);

                if (task == null)
                    return ApiResponse<TaskManagementResponse>.Failure(AppErrors.NotFound);

                var response = new TaskManagementResponse
                {
                    Id = task.Id,
                    TaskNumber = task.TaskNumber,
                    Title = task.Title,
                    Description = task.Description,
                    Status = task.Status,
                    Priority = task.Priority,
                    StartDate = task.StartDate,
                    EndDate = task.EndDate,
                    TextResults = task.TextResults,
                    ResultDates = task.ResultDates,
                    ResultUsers = task.ResultUsers,
                    FileResultPath = task.FileResultPath,
                    Files = task.TaskAttachments.Select(a => new TaskAttachmentResponse
                    {
                        FileName = a.FileName,
                        FilePath = a.FilePath,
                        FileType = a.FileType
                    }).ToList(),
                    Assignees = task.AssignedStaff.Select(s => new AssigneeResponse
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        Email = s.Email,
                        AvatarPath = s.AvatarPath
                    }).ToList()
                };

                return ApiResponse<TaskManagementResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching TaskManagement {Id}", id);
                return ApiResponse<TaskManagementResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, TaskManagementRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Starting UpdateAsync for TaskManagement Id: {Id}", id);

                var task = await _unitOfWork.Repository<TaskManagement>().GetByIdAsync(id, cancellationToken);
                if (task == null || task.IsDeleted)
                {
                    _logger.LogWarning("TaskManagement not found or deleted. Id: {Id}", id);
                    return ApiResponse<string>.Failure(new ErrorModel("Task not found.", AppStatusCode.NotFound));
                }

                _logger.LogInformation("TaskManagement found. Id: {Id}, Title: {Title}", task.Id, task.Title);

                // Validation
                if (string.IsNullOrWhiteSpace(request.Status))
                {
                    _logger.LogWarning("Validation failed: Status is required.");
                    return ApiResponse<string>.Failure(new ErrorModel("Status is required.", AppStatusCode.Failed));
                }

                if (string.IsNullOrWhiteSpace(request.Priority))
                {
                    _logger.LogWarning("Validation failed: Priority is required.");
                    return ApiResponse<string>.Failure(new ErrorModel("Priority is required.", AppStatusCode.Failed));
                }

                if (request.EndDate.Date < request.StartDate.Date)
                {
                    _logger.LogWarning("Validation failed: End date {EndDate} is before start date {StartDate}.", request.EndDate, request.StartDate);
                    return ApiResponse<string>.Failure(new ErrorModel("End date cannot be before start date.", AppStatusCode.Failed));
                }

                // Update basic fields
                task.Title = request.Title;
                task.Description = request.Description;
                task.Status = request.Status;
                task.Priority = request.Priority;
                task.StartDate = request.StartDate;
                task.EndDate = request.EndDate;

                _logger.LogInformation("Updated task fields for TaskManagement Id: {Id}", task.Id);

                // Handle attachments
                if (request.Files != null && request.Files.Any())
                {
                    string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                        _logger.LogInformation("Created uploads directory at: {UploadPath}", uploadPath);
                    }

                    foreach (var file in request.Files)
                    {
                        string fileName = $"{Guid.NewGuid()}_{file.FileName}";
                        string filePath = Path.Combine(uploadPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream, cancellationToken);
                        }

                        task.TaskAttachments.Add(new TaskAttachment
                        {
                            FileName = file.FileName,
                            FilePath = $"/uploads/{fileName}",
                            FileType = file.ContentType
                        });

                        _logger.LogInformation("Added attachment {FileName} to TaskManagement Id: {Id}", file.FileName, task.Id);
                    }
                }

                // Handle assignees safely
                // Handle assignees
                if (request.AssigneeIds != null && request.AssigneeIds.Any())
                {
                    _logger.LogInformation("Starting assignee update for TaskManagement Id: {Id}", task.Id);

                    // Remove unassigned staff
                    var toRemove = task.AssignedStaff.Where(s => !request.AssigneeIds.Contains(s.Id)).ToList();
                    foreach (var staff in toRemove)
                    {
                        _logger.LogInformation("Removing assignee {StaffId} from TaskManagement Id: {Id}", staff.Id, task.Id);
                        task.AssignedStaff.Remove(staff);
                    }

                    // Recalculate currentIds after removal
                    var currentIds = task.AssignedStaff.Select(s => s.Id).ToList();

                    // Add new staff
                    var toAddIds = request.AssigneeIds.Distinct().Except(currentIds).ToList();
                    if (toAddIds.Any())
                    {
                        _logger.LogInformation("Adding assignees {StaffIds} to TaskManagement Id: {Id}", string.Join(",", toAddIds), task.Id);
                        var staffToAdd = await _unitOfWork.Repository<Staff>()
                            .Query(s => toAddIds.Contains(s.Id), false)
                            .ToListAsync(cancellationToken);

                        foreach (var staff in staffToAdd)
                        {
                            task.AssignedStaff.Add(staff);
                            _logger.LogInformation("Added assignee {StaffId} to TaskManagement Id: {Id}", staff.Id, task.Id);
                        }
                    }
                }


                _unitOfWork.Repository<TaskManagement>().Update(task);
                _logger.LogInformation("Updated TaskManagement entity in repository for Id: {Id}", task.Id);

                await _unitOfWork.CompleteAsync(cancellationToken);
                _logger.LogInformation("Saved changes to database for TaskManagement Id: {Id}", task.Id);

                await SendAssignedUsersNotificationAsync(task.Id, "updated", cancellationToken);
                _logger.LogInformation("Sent notification for updated TaskManagement Id: {Id}", task.Id);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, task.Id.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating TaskManagement {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }



        public async Task<ApiResponse<PagedResponse<TaskManagementResponse>>> GetAllAsync(SearchRequest search, CancellationToken cancellationToken = default)
        {
            try
            {
                IQueryable<TaskManagement> query = _unitOfWork.Repository<TaskManagement>()
                    .Query()
                    .Include(x => x.TaskAttachments)
                    .Include(t => t.AssignedStaff);



                if (!string.IsNullOrWhiteSpace(search.SearchTerm))
                {
                    var term = search.SearchTerm.Trim().ToLower();
                    query = query.Where(x =>
                        (x.TaskNumber != null && x.TaskNumber.ToLower().Contains(term)) ||
                        (x.Status != null && x.Status.ToLower().Contains(term)) ||
                        (x.Priority != null && x.Priority.ToLower().Contains(term)));
                }

                var totalRecords = await query.CountAsync(cancellationToken);

                query = query.OrderByDescending(x => x.Id);

                var tasks = await query
                    .Skip((search.PageNumber - 1) * search.PageSize)
                    .Take(search.PageSize)
                    .Select(t => new TaskManagementResponse
                    {
                        Id = t.Id,
                        TaskNumber = t.TaskNumber,
                        Title = t.Title,
                        Description = t.Description,
                        Status = t.Status,
                        Priority = t.Priority,
                        StartDate = t.StartDate,
                        EndDate = t.EndDate,
                        IsDeleted = t.IsDeleted,
                        IsRedirected = t.IsRedirected,
                        TextResults = t.TextResults,
                        ResultDates = t.ResultDates,
                        ResultUsers = t.ResultUsers,
                        FileResultPath = t.FileResultPath,


                        Files = t.TaskAttachments.Select(a => new TaskAttachmentResponse
                        {
                            FileName = a.FileName,
                            FilePath = a.FilePath,
                            FileType = a.FileType
                        }).ToList(),

                        Assignees = t.AssignedStaff.Select(s => new AssigneeResponse
                        {
                            Id = s.Id,
                            FullName = s.FullName,
                            Email = s.Email,
                            AvatarPath = s.AvatarPath,
                        }).ToList(),
                    })
                .ToListAsync(cancellationToken);

                var pagedResponse = new PagedResponse<TaskManagementResponse>(tasks, totalRecords, search.PageNumber, search.PageSize);

                return ApiResponse<PagedResponse<TaskManagementResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching TaskManagement records");
                return ApiResponse<PagedResponse<TaskManagementResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }


        ///////////////////////////
        public async Task<ApiResponse<string>> UpdateTaskStatusAsync(int taskId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;

                if (string.IsNullOrEmpty(userId))
                    return ApiResponse<string>.Failure(new ErrorModel("User not authenticated", AppStatusCode.Unauthorized));

                var task = await _unitOfWork.Repository<TaskManagement>()
                    .GetByIdAsync(taskId, cancellationToken);

                if (task == null)
                    return ApiResponse<string>.Failure(new ErrorModel("Task not found", AppStatusCode.NotFound));

                var user = await _unitOfWork.Repository<ApplicationUser>()
                          .Query(u => u.Id == userId, false)
                          .FirstOrDefaultAsync(cancellationToken);

                if (user == null)
                    return ApiResponse<string>.Failure(new ErrorModel("User not found", AppStatusCode.Failed));

                var staff = await _unitOfWork.Repository<Staff>()
                         .Query(s => s.UserLoginId == user.Id)
                         .Include(s => s.JobLevel)
                         .FirstOrDefaultAsync(cancellationToken);

                if (staff == null)
                    return ApiResponse<string>.Failure(new ErrorModel("Staff not found", AppStatusCode.Failed));

                if (task.Status == "تم التنفيذ")
                {
                    return ApiResponse<string>.Failure(new ErrorModel("لقد تم تغيير الحالة بالفعل", AppStatusCode.Failed));
                }

                string newStatus = task.Status?.Trim() ?? "";
                string jobLevelName = staff.JobLevel?.Name?.Trim();

                if (string.IsNullOrEmpty(jobLevelName))
                {
                    return ApiResponse<string>.Failure(new ErrorModel("Job level not found", AppStatusCode.Failed));
                }


                if (jobLevelName == "مدير" || jobLevelName == "تيم ليدر" || jobLevelName == "رئيس قسم" || jobLevelName == "مشرف" || jobLevelName == "رئيس فريق" || jobLevelName == "مشرف قسم")
                {
                    newStatus = "تم التنفيذ";
                }
                else if (jobLevelName == "موظف" || jobLevelName == "متدرب" || jobLevelName == "سكرتير" || jobLevelName == "عامل")
                {
                    newStatus = "قيد المراجعة";
                }
                else
                {
                    return ApiResponse<string>.Failure(new ErrorModel("لا يمكن تغيير الحالة الحالية", AppStatusCode.Failed));
                }

                task.Status = newStatus;
                _unitOfWork.Repository<TaskManagement>().Update(task);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // إرسال إشعار
                await SendAssignedUsersNotificationAsync(task.Id, "status_updated", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, $"تم تحديث حالة المهمة إلى: {newStatus}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating task status for TaskId {taskId}");
                return ApiResponse<string>.Failure(new ErrorModel(ex.Message, AppStatusCode.Failed));
            }
        }

        public async Task<ApiResponse<string>> GetCurrentUserJobLevelAsync(CancellationToken cancellationToken = default)
        {
            try
            {

                var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;

                if (string.IsNullOrEmpty(userId))
                    return ApiResponse<string>.Failure(new ErrorModel("User not authenticated", AppStatusCode.Unauthorized));


                var user = await _unitOfWork.Repository<ApplicationUser>()
                          .Query(u => u.Id == userId, false)
                          .FirstOrDefaultAsync(cancellationToken);

                if (user == null)
                    return ApiResponse<string>.Failure(new ErrorModel("User not found", AppStatusCode.Failed));


                var staff = await _unitOfWork.Repository<Staff>()
                         .Query(s => s.UserLoginId == user.Id)
                         .Include(s => s.JobLevel)
                         .FirstOrDefaultAsync(cancellationToken);

                if (staff == null)
                    return ApiResponse<string>.Failure(new ErrorModel("Staff not found", AppStatusCode.Failed));


                var jobLevelName = staff.JobLevel?.Name;

                if (string.IsNullOrEmpty(jobLevelName))
                    return ApiResponse<string>.Failure(new ErrorModel("Job level not assigned", AppStatusCode.Failed));


                return ApiResponse<string>.Success(AppErrors.Success, jobLevelName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching job level for current user");
                return ApiResponse<string>.Failure(new ErrorModel("حدث خطأ أثناء جلب المستوى الوظيفي", AppStatusCode.Failed));
            }
        }

        private async Task SendAssignedUsersNotificationAsync(int taskId, string action, CancellationToken cancellationToken = default)
        {
            var notificationType = action switch
            {
                "assigned" => "Task.Assigned",
                "status_updated" => "Task.StatusUpdated",
                "created" => "Task.Created",
                "updated" => "Task.Updated",
                _ => "Task.Notification"
            };

            var message = action switch
            {
                "assigned" => $"تم تعيين مهمة جديدة رقم {taskId} لك",
                "status_updated" => $"تم تحديث حالة المهمة رقم {taskId}",
                "created" => $"تم إنشاء مهمة جديدة رقم {taskId}",
                "updated" => $"تم تحديث المهمة رقم {taskId}",
                _ => $"تم تنفيذ إجراء '{action}' على المهمة رقم {taskId}"
            };

            // Load task including assigned staff (safe: use asNoTracking)
            var task = await _unitOfWork.Repository<TaskManagement>()
                .Query(t => t.Id == taskId, asNoTracking: true)
                .Include(t => t.AssignedStaff)
                .FirstOrDefaultAsync(cancellationToken);

            if (task == null || task.AssignedStaff == null || !task.AssignedStaff.Any())
                return;

            var recipientUserIds = task.AssignedStaff
                .Where(s => !string.IsNullOrWhiteSpace(s.UserLoginId))
                .Select(s => s.UserLoginId!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (recipientUserIds.Count == 0)
                return;

            var url = $"/taskManagement/{task.Id}";

            var sendTasks = recipientUserIds.Select(async userId =>
            {
                try
                {
                    var res = await _notificationService.CreateNotificationAsync(
                        userId,
                        message,
                        notificationType,
                        url,
                        cancellationToken);

                    if (res == null || !res.IsSuccess)
                    {
                        _logger.LogWarning("Failed creating notification for user {UserId}. Response: {Message}", userId, res?.Message);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to send notification to user {UserId}", userId);
                }
            });

            await Task.WhenAll(sendTasks);
        }


        public async Task<ApiResponse<string>> AddTaskResultAsync(int taskId, List<string>? textResults,IFormFile? fileResult, CancellationToken cancellationToken = default)
        {
            try
            {
                var task = await _unitOfWork.Repository<TaskManagement>()
                    .GetByIdAsync(taskId, cancellationToken);

                if (task == null)
                    return ApiResponse<string>.Failure(new ErrorModel("Task not found.", AppStatusCode.NotFound));

                var claims = _httpContextAccessor.HttpContext?.User?.Claims;
                if (claims != null)
                {
                    foreach (var c in claims)
                    {
                        _logger.LogInformation("Claim: {Type} = {Value}", c.Type, c.Value);
                    }
                }


                var currentUser = _httpContextAccessor.HttpContext?.User?
                         .FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname")?.Value
                         ?? "مستخدم غير معروف";


                if (textResults != null && textResults.Any())
                {
                    task.TextResults ??= new List<string>();
                    task.ResultDates ??= new List<DateTime>();
                    task.ResultUsers ??= new List<string>();

                    foreach (var text in textResults)
                    {
                        task.TextResults.Add(text);
                        task.ResultDates.Add(DateTime.UtcNow);
                        task.ResultUsers.Add(currentUser);
                    }
                }

                if (fileResult != null)
                {
                    string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "taskResults");
                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    string fileName = $"{Guid.NewGuid()}_{fileResult.FileName}";
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await fileResult.CopyToAsync(stream, cancellationToken);

                    task.FileResultPath = $"/uploads/taskResults/{fileName}";
                }

                _unitOfWork.Repository<TaskManagement>().Update(task);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, task.Id.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving task result.");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

    }
}