using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.CRMModule.Activities;
using mogaERP.Domain.Interfaces.CRMModule;
using mogaERP.Domain.Interfaces.Notifications;

namespace mogaERP.Services.Services.CRMModule
{
    public class FollowUpActivityService : IFollowUpActivityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;
        private readonly ILogger<FollowUpActivity> _logger;

        public FollowUpActivityService(IUnitOfWork unitOfWork, INotificationService notificationService, ILogger<FollowUpActivity> logger)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task<ApiResponse<string>> CreateAsync(FollowUpActivityRequest request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Subject))
                    return ApiResponse<string>.Failure(new ErrorModel("يجب إدخال عنوان المتابعة", AppStatusCode.Failed));

                var followUp = new FollowUpActivity
                {
                    Subject = request.Subject,
                    Description = request.Description,
                    ScheduledDate = request.ScheduledDate,
                    FollowUpDate = request.FollowUpDate,
                    NextAction = request.NextAction,
                    Outcome = request.Outcome,
                    RelatedToId = request.RelatedToId,
                    RelatedToType = request.RelatedToType,
                    AssignedToId = string.IsNullOrWhiteSpace(request.AssignedToId) ? null : int.Parse(request.AssignedToId),
                    Status = ActivityStatus.Scheduled,
                    CustomerName = request.CustomerName,
                    CustomerPhone = request.CustomerPhone,
                    
                };

                await _unitOfWork.Repository<FollowUpActivity>().AddAsync(followUp, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // send notification to assigned user
                await SendFollowUpNotificationsAsync(followUp.Id, "created", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, followUp.Id.ToString());
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<IReadOnlyList<FollowUpActivityResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken)
        {
            try
            {
                var query = _unitOfWork.Repository<FollowUpActivity>().Query(x => true);

                if (!string.IsNullOrWhiteSpace(searchRequest.SearchTerm))
                {
                    var term = searchRequest.SearchTerm.ToLower();
                    query = query.Where(x =>
                        x.Subject.ToLower().Contains(term) ||
                        (x.Description ?? "").ToLower().Contains(term)
                    );
                }

                var followUps = await query
                    .OrderByDescending(x => x.ScheduledDate)
                    .ToListAsync(cancellationToken);

                var result = new List<FollowUpActivityResponse>();

                foreach (var x in followUps)
                {
                    string? relatedName = null;
                    string? relatedPhone = null;

                    if (x.RelatedToType == nameof(Leads))
                    {
                        var lead = await _unitOfWork.Repository<Leads>()
                            .GetByIdAsync(x.RelatedToId ?? 0, cancellationToken);
                        if (lead != null)
                        {
                            relatedName = lead.CompanyName;
                            relatedPhone = lead.PhoneNumber;
                        }
                    }
                    else if (x.RelatedToType == nameof(Customer))
                    {
                        var customer = await _unitOfWork.Repository<Customer>()
                            .GetByIdAsync(x.RelatedToId ?? 0, cancellationToken);
                        if (customer != null)
                        {
                            relatedName = customer.Name;
                            relatedPhone = customer.PhoneNumber;
                        }
                    }

                    result.Add(new FollowUpActivityResponse
                    {
                        Id = x.Id,
                        Subject = x.Subject,
                        Status = x.Status.ToString(),
                        Outcome = x.Outcome?.ToString(),
                        ScheduledDate = x.ScheduledDate,
                        FollowUpDate = x.FollowUpDate,
                        NextAction = x.NextAction,
                        Description = x.Description,
                        RelatedToType = x.RelatedToType,
                        RelatedToId = x.RelatedToId,
                        RelatedName = relatedName,
                        RelatedPhone = relatedPhone,
                        AssignedToName = x.AssignedTo?.FullName,
                        IsDeleted = x.IsDeleted,
                        CustomerName= x.CustomerName,
                        CustomerPhone= x.CustomerPhone,
                    });
                }

                return ApiResponse<IReadOnlyList<FollowUpActivityResponse>>.Success(AppErrors.Success, result);
            }
            catch (Exception)
            {
                return ApiResponse<IReadOnlyList<FollowUpActivityResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<FollowUpActivityResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var followUp = await _unitOfWork.Repository<FollowUpActivity>().GetByIdAsync(id, cancellationToken);
                if (followUp == null)
                    return ApiResponse<FollowUpActivityResponse>.Failure(AppErrors.NotFound);

                string? relatedName = null;
                string? relatedPhone = null;
                if (followUp.RelatedToType == nameof(Leads))
                {
                    var lead = await _unitOfWork.Repository<Leads>()
                        .GetByIdAsync(followUp.RelatedToId ?? 0, cancellationToken);

                    if (lead != null)
                    {
                        relatedName = lead.CompanyName;
                        relatedPhone = lead.PhoneNumber;
                    }
                }
                else if (followUp.RelatedToType == nameof(Customer))
                {
                    var customer = await _unitOfWork.Repository<Customer>()
                        .GetByIdAsync(followUp.RelatedToId ?? 0, cancellationToken);

                    if (customer != null)
                    {
                        relatedName = customer.Name;
                        relatedPhone = customer.PhoneNumber;
                    }
                }
                var response = new FollowUpActivityResponse
                {
                    Id = followUp.Id,
                    Subject = followUp.Subject,
                    Status = followUp.Status.ToString(),
                    Outcome = followUp.Outcome?.ToString(),
                    ScheduledDate = followUp.ScheduledDate,
                    FollowUpDate = followUp.FollowUpDate,
                    NextAction = followUp.NextAction,
                    Description = followUp.Description,
                    RelatedToType = followUp.RelatedToType,
                    RelatedToId = followUp.RelatedToId,
                    RelatedName = relatedName,
                    RelatedPhone = relatedPhone,
                    AssignedToName = followUp.AssignedTo?.FullName,
                    AssignedToId = followUp.AssignedToId ?? 0,
                    IsDeleted = followUp.IsDeleted,
                    CustomerName = followUp.CustomerName,
                    CustomerPhone = followUp.CustomerPhone,
                };

                return ApiResponse<FollowUpActivityResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception)
            {
                return ApiResponse<FollowUpActivityResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, FollowUpActivityRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var followUp = await _unitOfWork.Repository<FollowUpActivity>().GetByIdAsync(id, cancellationToken);
                if (followUp == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                followUp.Subject = request.Subject;
                followUp.Description = request.Description;
                followUp.ScheduledDate = request.ScheduledDate;
                followUp.FollowUpDate = request.FollowUpDate;
                followUp.Outcome = request.Outcome;
                followUp.NextAction = request.NextAction;
                followUp.RelatedToId = request.RelatedToId;
                followUp.RelatedToType = request.RelatedToType;
                followUp.AssignedToId = string.IsNullOrWhiteSpace(request.AssignedToId) ? null : int.Parse(request.AssignedToId);
                followUp.CustomerName = request.CustomerName;
                followUp.CustomerPhone = request.CustomerPhone;

                _unitOfWork.Repository<FollowUpActivity>().Update(followUp);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // send notification to assigned user
                await SendFollowUpNotificationsAsync(followUp.Id, "updated", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var followUp = await _unitOfWork.Repository<FollowUpActivity>().GetByIdAsync(id, cancellationToken);
                if (followUp == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                followUp.IsDeleted = !followUp.IsDeleted;

                _unitOfWork.Repository<FollowUpActivity>().Update(followUp);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // send notification to assigned user
                await SendFollowUpNotificationsAsync(followUp.Id, "deleted", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task SendFollowUpNotificationsAsync(int followUpId, string action, CancellationToken cancellationToken = default)
        {
            try
            {
                var followUp = await _unitOfWork.Repository<FollowUpActivity>()
                    .Query(f => f.Id == followUpId, asNoTracking: true)
                    .Include(f => f.AssignedTo)
                    .FirstOrDefaultAsync(cancellationToken);

                if (followUp == null)
                    return;

                var userId = followUp.AssignedTo?.UserLoginId;
                if (string.IsNullOrWhiteSpace(userId))
                    return;

                var notificationType = action switch
                {
                    "created" => "FollowUp.Created",
                    "updated" => "FollowUp.Updated",
                    "deleted" => "FollowUp.Deleted",
                    _ => "FollowUp.Notification"
                };

                var dateStr = followUp.ScheduledDate.ToString("yyyy-MM-dd");
                var message = action switch
                {
                    "created" => $"تم تخصيص متابعة جديدة '{followUp.Subject}' بتاريخ {dateStr}",
                    "updated" => $"تم تحديث المتابعة '{followUp.Subject}' المقررة بتاريخ {dateStr}",
                    "deleted" => $"تم حذف المتابعة '{followUp.Subject}'",
                    _ => $"تم تنفيذ إجراء '{action}' على المتابعة '{followUp.Subject}'"
                };

                var url = $"/Activities/followups/{followUp.Id}";

                // best-effort send
                try
                {
                    await _notificationService.CreateNotificationAsync(userId, message, notificationType, url, cancellationToken);
                }
                catch
                {
                    _logger.LogWarning("فشل إرسال الإشعار للمستخدم {UserId}", userId);
                }
            }
            catch
            {
                _logger.LogError("خطأ أثناء إرسال إشعارات المتابعة للمتابعة {FollowUpId}", followUpId);
            }
        }

    }
}
