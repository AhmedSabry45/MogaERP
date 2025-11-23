using mogaERP.Domain.Contracts.CRMModule.Activities;
using mogaERP.Domain.Interfaces.CRMModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.CRMModule
{
    public class CallActivityService : ICallActivityService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CallActivityService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<string>> CreateAsync(CallActivityRequest request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Subject))
                    return ApiResponse<string>.Failure(new ErrorModel("يجب إدخال عنوان المكالمة", AppStatusCode.Failed));

                var call = new CallActivity
                {
                    Subject = request.Subject,
                    CallType = Enum.TryParse<CallType>(request.CallType, true, out var callType)
                        ? callType
                        : CallType.Outgoing,
                    DurationInSeconds = request.DurationInSeconds,
                    Notes = request.Notes,
                    RelatedToId = request.RelatedToId,
                    RelatedToType = request.RelatedToType,
                    AssignedToId = request.AssignedToId,
                    ScheduledDate = request.ScheduledDate,
                    Outcome = string.IsNullOrWhiteSpace(request.Outcome) ? null : Enum.TryParse<Outcome>(request.Outcome, true, out var parsedOutcome)
                        ? parsedOutcome
                        : null,
                    Status = ActivityStatus.Completed
                };

                await _unitOfWork.Repository<CallActivity>().AddAsync(call, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, call.Id.ToString());
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<IReadOnlyList<CallActivityResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken)
        {
            try
            {
                var query = _unitOfWork.Repository<CallActivity>().Query(x => true);

                if (!string.IsNullOrWhiteSpace(searchRequest.SearchTerm))
                {
                    var term = searchRequest.SearchTerm.ToLower();
                    query = query.Where(x => x.Subject.ToLower().Contains(term) || (x.Notes ?? "").ToLower().Contains(term));
                }

                var calls = await query
                    .OrderByDescending(x => x.ScheduledDate)
                    .ToListAsync(cancellationToken);

                var result = calls.Select(x => new CallActivityResponse
                {
                    Id = x.Id,
                    Subject = x.Subject,
                    CallType = x.CallType.ToString(),
                    Status = x.Status.ToString(),
                    Outcome = x.Outcome?.ToString(),
                    DurationInSeconds = x.DurationInSeconds,
                    Notes = x.Notes,
                    ScheduledDate = x.ScheduledDate,
                    EndDate = x.EndDate,
                    RelatedToType = x.RelatedToType,
                    RelatedToId = x.RelatedToId,
                     IsDeleted = x.IsDeleted
                }).ToList();

                return ApiResponse<IReadOnlyList<CallActivityResponse>>.Success(AppErrors.Success, result);
            }
            catch (Exception)
            {
                return ApiResponse<IReadOnlyList<CallActivityResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<CallActivityResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var call = await _unitOfWork.Repository<CallActivity>().GetByIdAsync(id, cancellationToken);
                if (call == null)
                    return ApiResponse<CallActivityResponse>.Failure(AppErrors.NotFound);

                var response = new CallActivityResponse
                {
                    Id = call.Id,
                    Subject = call.Subject,
                    CallType = call.CallType.ToString(),
                    Status = call.Status.ToString(),
                    Outcome = call.Outcome?.ToString(),
                    DurationInSeconds = call.DurationInSeconds,
                    Notes = call.Notes,
                    ScheduledDate = call.ScheduledDate,
                    EndDate = call.EndDate,
                    AssignedToId = call.AssignedToId ?? 0,
                    RelatedToId = call.RelatedToId,
                    RelatedToType = call.RelatedToType,
                    IsDeleted = call.IsDeleted,
                };

                return ApiResponse<CallActivityResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception)
            {
                return ApiResponse<CallActivityResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, CallActivityRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var call = await _unitOfWork.Repository<CallActivity>().GetByIdAsync(id, cancellationToken);
                if (call == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                call.Subject = request.Subject;
                call.CallType = Enum.TryParse<CallType>(request.CallType, true, out var callType)
                    ? callType
                    : call.CallType;
                call.DurationInSeconds = request.DurationInSeconds;
                call.Notes = request.Notes;
                call.ScheduledDate = request.ScheduledDate;
                call.RelatedToId = request.RelatedToId;
                call.RelatedToType = request.RelatedToType;
                call.AssignedToId = request.AssignedToId;

                _unitOfWork.Repository<CallActivity>().Update(call);
                await _unitOfWork.CompleteAsync(cancellationToken);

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
                var call = await _unitOfWork.Repository<CallActivity>().GetByIdAsync(id, cancellationToken);
                if (call == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                call.IsDeleted = !call.IsDeleted;

                _unitOfWork.Repository<CallActivity>().Update(call);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
