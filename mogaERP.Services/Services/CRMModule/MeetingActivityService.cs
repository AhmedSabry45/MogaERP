using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.CRMModule.Activities;
using mogaERP.Domain.Interfaces.CRMModule;
using mogaERP.Domain.Interfaces.Notifications;

namespace mogaERP.Services.Services.CRMModule
{
    public class MeetingActivityService : IMeetingActivityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MeetingActivityService> _logger;
        private readonly INotificationService _notificationService;

        public MeetingActivityService(IUnitOfWork unitOfWork, ILogger<MeetingActivityService> logger, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _notificationService = notificationService;
        }

        public async Task<ApiResponse<string>> CreateAsync(MeetingActivityRequest request, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(request));
                if (string.IsNullOrWhiteSpace(request.Subject))
                    return ApiResponse<string>.Failure(new ErrorModel("يجب إدخال عنوان الاجتماع", AppStatusCode.Failed));

                var meeting = new MeetingActivity
                {
                    Subject = request.Subject,
                    Description = request.Description,
                    Location = request.Location,
                    ScheduledDate = request.ScheduledDate,
                    EndDate = request.EndDate,
                    RelatedToId = request.RelatedToId,
                    RelatedToType = request.RelatedToType,
                    AssignedToId = request.AssignedToId,
                    Status = ActivityStatus.Scheduled
                };
                if (request.AttendeeIds != null && request.AttendeeIds.Any())
                {
                    var attendees = await _unitOfWork.Repository<Staff>()
                    .Query(s => request.AttendeeIds.Contains(s.Id), false)
                    .ToListAsync(cancellationToken);

                    foreach (var attendee in attendees)
                    {
                        meeting.Attendees.Add(attendee);
                    }
                }
                await _unitOfWork.Repository<MeetingActivity>().AddAsync(meeting, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // send notifications to attendees about the new meeting
                await SendMeetingNotificationsAsync(meeting.Id, "created", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, meeting.Id.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating meeting activity");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<MeetingActivityResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                IQueryable<MeetingActivity> query = _unitOfWork.Repository<MeetingActivity>()
                    .Query(x => true)
                    .Include(x => x.AssignedTo)
                    .Include(x => x.Attendees);

                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    var term = request.SearchTerm.ToLower();
                    query = query.Where(x =>
                        x.Subject.ToLower().Contains(term) ||
                        (x.Description ?? "").ToLower().Contains(term));
                }

                query = query.OrderByDescending(x => x.ScheduledDate);

                // Pagination
                var totalCount = await query.CountAsync(cancellationToken);
                var meetings = await query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                var result = meetings.Select(x => new MeetingActivityResponse
                {
                    Id = x.Id,
                    Subject = x.Subject,
                    Status = x.Status.ToString(),
                    ScheduledDate = x.ScheduledDate,
                    EndDate = x.EndDate,
                    Location = x.Location,
                    Description = x.Description,
                    RelatedToId = x.RelatedToId,
                    RelatedToType = x.RelatedToType,
                    IsDeleted =x.IsDeleted,
                    AssignedToName = x.AssignedTo?.FullName ?? string.Empty,
                    Attendees = x.Attendees.Select(a => new AttendeeDto
                    {
                        Id = a.Id,
                        FullName = a.FullName,
                        AvatarPath = a.AvatarPath
                    }).ToList()
                }).ToList();

                return ApiResponse<PagedResponse<MeetingActivityResponse>>.Success(
                    AppErrors.Success,
                    new PagedResponse<MeetingActivityResponse>(result, totalCount, request.PageNumber, request.PageSize)
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching meetings");
                return ApiResponse<PagedResponse<MeetingActivityResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<MeetingActivityResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new MeetingActivitySpecification(id);
                var meeting = await _unitOfWork.Repository<MeetingActivity>()
                    .GetEntityWithSpecAsync(spec, cancellationToken);

                if (meeting == null)
                    return ApiResponse<MeetingActivityResponse>.Failure(AppErrors.NotFound);

                var response = new MeetingActivityResponse
                {
                    Id = meeting.Id,
                    Subject = meeting.Subject,
                    Status = meeting.Status.ToString(),
                    ScheduledDate = meeting.ScheduledDate,
                    EndDate = meeting.EndDate,
                    Location = meeting.Location,
                    Description = meeting.Description,
                    RelatedToId = meeting.RelatedToId,
                    RelatedToType = meeting.RelatedToType,
                    IsDeleted = meeting.IsDeleted,

                    AssignedToName = meeting.AssignedTo?.FullName ?? string.Empty,
                    Attendees = meeting.Attendees.Select(a => new AttendeeDto
                    {
                        Id = a.Id,
                        FullName = a.FullName,
                        AvatarPath = a.AvatarPath
                    }).ToList()

                };

                return ApiResponse<MeetingActivityResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching meeting details");
                return ApiResponse<MeetingActivityResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, MeetingActivityRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var meeting = await _unitOfWork.Repository<MeetingActivity>().GetByIdAsync(id, cancellationToken);
                if (meeting == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                meeting.Subject = request.Subject;
                meeting.Description = request.Description;
                meeting.Location = request.Location;
                meeting.ScheduledDate = request.ScheduledDate;
                meeting.EndDate = request.EndDate;
                meeting.RelatedToId = request.RelatedToId;
                meeting.RelatedToType = request.RelatedToType;
                meeting.AssignedToId = request.AssignedToId;

                _unitOfWork.Repository<MeetingActivity>().Update(meeting);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // send notifications to attendees about the update
                await SendMeetingNotificationsAsync(meeting.Id, "updated", cancellationToken);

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
                var meeting = await _unitOfWork.Repository<MeetingActivity>().GetByIdAsync(id, cancellationToken);
                if (meeting == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                meeting.IsDeleted = !meeting.IsDeleted;

                _unitOfWork.Repository<MeetingActivity>().Update(meeting);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // send notifications to attendees about the cancellation
                await SendMeetingNotificationsAsync(meeting.Id, "canceled", cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task SendMeetingNotificationsAsync(int meetingId, string action, CancellationToken cancellationToken = default)
        {
            try
            {
                var meeting = await _unitOfWork.Repository<MeetingActivity>()
                    .Query(m => m.Id == meetingId, asNoTracking: true)
                    .Include(m => m.Attendees)
                    .Include(m => m.AssignedTo)
                    .FirstOrDefaultAsync(cancellationToken);

                if (meeting == null)
                    return;

                var notificationType = action switch
                {
                    "created" => "MeetingNotification.Created",
                    "updated" => "MeetingNotification.Updated",
                    "canceled" => "MeetingNotification.Canceled",
                    _ => "MeetingNotification.General"
                };

                var dateStr = meeting.ScheduledDate.ToString("yyyy-MM-dd HH:mm");
                var message = action switch
                {
                    "created" => $"تم دعوتك لحضور الاجتماع '{meeting.Subject}' المقرر بتاريخ {dateStr}",
                    "updated" => $"تم تحديث الاجتماع '{meeting.Subject}' المقرر بتاريخ {dateStr}",
                    "canceled" => $"تم إلغاء الاجتماع '{meeting.Subject}'",
                    _ => $"تم تنفيذ إجراء '{action}' على الاجتماع '{meeting.Subject}'"
                };

                var recipients = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                if (meeting.AssignedTo != null && !string.IsNullOrWhiteSpace(meeting.AssignedTo.UserLoginId))
                    recipients.Add(meeting.AssignedTo.UserLoginId);

                if (meeting.Attendees != null && meeting.Attendees.Any())
                {
                    foreach (var attendee in meeting.Attendees)
                    {
                        if (!string.IsNullOrWhiteSpace(attendee.UserLoginId))
                            recipients.Add(attendee.UserLoginId);
                    }
                }

                if (!recipients.Any())
                    return;

                var url = $"/Activities/Meetings/{meeting.Id}";

                var tasks = recipients.Select(async userId =>
                {
                    try
                    {
                        var res = await _notificationService.CreateNotificationAsync(userId, message, notificationType, url, cancellationToken);
                        if (res == null || !res.IsSuccess)
                            _logger.LogWarning("Failed creating meeting notification for user {UserId}. Response: {Response}", userId, res?.Message);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed sending meeting notification to user {UserId}", userId);
                    }
                });

                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending meeting notifications for meeting {MeetingId}", meetingId);
            }
        }
    }
}
