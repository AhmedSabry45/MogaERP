using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.AccountingModule.FiscalYear;
using mogaERP.Domain.Interfaces.AccountingModule;
using System.Transactions;

namespace mogaERP.Services.Services.AccountingModule;
public class FiscalYearService(IUnitOfWork unitOfWork, ILogger<FiscalYearService> logger, IDailyRestrictionService dailyRestrictionService
) : IFiscalYearService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;
    private readonly ILogger<FiscalYearService> _logger = logger;

    public async Task<ApiResponse<string>> CreateAsync(FiscalYearRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var overlap = await _unitOfWork.Repository<FiscalYear>()
                .Query(x => !x.IsDeleted &&
                    (x.StartDate <= request.EndDate && x.EndDate >= request.StartDate))
                .AnyAsync(cancellationToken);

            if (overlap)
                return ApiResponse<string>.Failure(new ErrorModel("يوجد سنة مالية متداخلة مع الفترة المحددة.", AppStatusCode.Conflict));

            var entity = new FiscalYear
            {
                StartDate = request.StartDate,
                EndDate = request.EndDate,
            };

            await _unitOfWork.Repository<FiscalYear>().AddAsync(entity, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess, entity.Id.ToString());
        }
        catch
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _unitOfWork.Repository<FiscalYear>().GetByIdAsync(id, cancellationToken);

            if (entity == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            entity.IsDeleted = true;

            _unitOfWork.Repository<FiscalYear>().Update(entity);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
        }
        catch (Exception)
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<IReadOnlyList<FiscalYearResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Repository<FiscalYear>().Query(x => !x.IsDeleted);


        if (!string.IsNullOrWhiteSpace(searchRequest.SearchTerm))
        {
            if (DateOnly.TryParse(searchRequest.SearchTerm, out var date))
                query = query.Where(x => x.StartDate == date || x.EndDate == date);
        }

        var list = await query.Select(x => new FiscalYearResponse
        {
            Id = x.Id,
            StartDate = x.StartDate,
            EndDate = x.EndDate,

        }).ToListAsync(cancellationToken);


        return ApiResponse<IReadOnlyList<FiscalYearResponse>>.Success(AppErrors.Success, list);
    }

    public async Task<ApiResponse<FiscalYearResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.Repository<FiscalYear>()
                        .Query(x => x.Id == id && !x.IsDeleted)
                        .Include(x => x.CreatedBy)
                        .Include(x => x.UpdatedBy)
                        .FirstOrDefaultAsync(cancellationToken);

        if (entity == null)
            return ApiResponse<FiscalYearResponse>.Failure(AppErrors.NotFound, new FiscalYearResponse());

        var response = new FiscalYearResponse
        {
            Id = entity.Id,
            EndDate = entity.EndDate,
            StartDate = entity.StartDate,

            CreatedBy = entity.CreatedBy.UserName,
            UpdatedById = entity.UpdatedById,
            CreatedOn = entity.CreatedOn,
            CreatedById = entity.CreatedById,
            UpdatedBy = entity.UpdatedBy != null ? entity.UpdatedBy.UserName : null,
            UpdatedOn = entity.UpdatedOn
        };

        return ApiResponse<FiscalYearResponse>.Success(AppErrors.Success, response);
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, FiscalYearRequest request, CancellationToken cancellationToken = default)
    {

        var entity = await _unitOfWork.Repository<FiscalYear>()
                        .Query(x => x.Id == id && !x.IsDeleted, false)
                        .FirstOrDefaultAsync(cancellationToken);

        if (entity is null)
            return ApiResponse<string>.Failure(AppErrors.NotFound);

        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;

        _unitOfWork.Repository<FiscalYear>().Update(entity);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
    }

    public async Task<ApiResponse<string>> CloseLatestFiscalYearAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Starting fiscal year closing process");

            // ===========================
            // 1) أحضار آخر سنة مالية
            // ===========================
            var latestFiscalYear = await _unitOfWork.Repository<FiscalYear>()
                .Query(x => !x.IsDeleted)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestFiscalYear == null)
            {
                return ApiResponse<string>.Failure(new ErrorModel(
                    "No fiscal year found to close.", AppStatusCode.Conflict));
            }

            if (latestFiscalYear.Status == FiscalYearStatus.Close)
            {
                return ApiResponse<string>.Failure(new ErrorModel(
                    "Latest fiscal year is already closed.", AppStatusCode.Conflict));
            }

            var fyStart = latestFiscalYear.StartDate.ToDateTime(TimeOnly.MinValue);
            var fyEnd = latestFiscalYear.EndDate.ToDateTime(TimeOnly.MaxValue);

            // ==========================================
            // 2) ترحيل القيود غير المرحلة اوتوماتيكيا
            // ==========================================
            var unposted = await _unitOfWork.Repository<DailyRestriction>()
                .Query(x => !x.IsDeleted &&
                            x.RestrictionDate >= fyStart &&
                            x.RestrictionDate <= fyEnd &&
                            !x.IsPosted)
                .ToListAsync(cancellationToken);

            foreach (var r in unposted)
            {
                r.IsPosted = true;
                r.PostedDate = DateTime.UtcNow;
                _unitOfWork.Repository<DailyRestriction>().Update(r);
            }

            if (unposted.Any())
                await _unitOfWork.CompleteAsync(cancellationToken);

            // ====================================
            // 3) تحميل شجرة الحسابات (الأصلية)
            // ====================================
            var accounts = await _unitOfWork.Repository<AccountTree>()
                .Query(x => !x.IsDeleted && x.IsActive)
                .ToListAsync(cancellationToken);

            var revenueAccounts = accounts.Where(x => x.AllowPosting && !x.IsParent && x.AccountNumber.StartsWith("3")).ToList();
            var expenseAccounts = accounts.Where(x => x.AllowPosting && !x.IsParent && x.AccountNumber.StartsWith("4")).ToList();

            // ========================
            // 4) بناء قيد الإقفال
            // ========================
            var closingDetails = new List<DailyRestrictionDetail>();
            decimal totalRevenues = 0;
            decimal totalExpenses = 0;

            foreach (var acc in revenueAccounts)
            {
                var bal = await GetAccountFinalBalanceAsync(acc.Id, fyEnd);
                var amount = Math.Abs(bal);
                if (amount == 0) continue;

                totalRevenues += amount;

                closingDetails.Add(new DailyRestrictionDetail
                {
                    AccountId = acc.Id,
                    Debit = amount,
                    Credit = 0,
                    CostCenterId = acc.CostCenterId,
                    Note = $"إقفال حساب الإيرادات {acc.NameAR} ({acc.AccountNumber}) بمبلغ {amount:N2}"
                });
            }

            foreach (var acc in expenseAccounts)
            {
                var bal = await GetAccountFinalBalanceAsync(acc.Id, fyEnd);
                var amount = Math.Abs(bal);
                if (amount == 0) continue;

                totalExpenses += amount;

                closingDetails.Add(new DailyRestrictionDetail
                {
                    AccountId = acc.Id,
                    Debit = 0,
                    Credit = amount,
                    CostCenterId = acc.CostCenterId,
                    Note = $"إقفال حساب المصروفات {acc.NameAR} ({acc.AccountNumber}) بمبلغ {amount:N2}"
                });
            }

            if (!closingDetails.Any())
            {
                return ApiResponse<string>.Failure(new ErrorModel(
                    "No balances found to close for revenues or expenses.",
                    AppStatusCode.Conflict));
            }

            // ==========================================
            // 5) الربح أو الخسارة → حساب 204
            // ==========================================
            var netPL = totalRevenues - totalExpenses;
            var plAccount = accounts.FirstOrDefault(x => x.AccountNumber == "204");

            if (plAccount == null)
            {
                return ApiResponse<string>.Failure(new ErrorModel(
                    "P&L account (204) not found in chart of accounts.",
                    AppStatusCode.Conflict));
            }

            if (netPL != 0)
            {
                if (netPL > 0)
                {
                    closingDetails.Add(new DailyRestrictionDetail
                    {
                        AccountId = plAccount.Id,
                        Debit = 0,
                        Credit = netPL,
                        CostCenterId = plAccount.CostCenterId,
                        Note = $"إثبات صافي ربح السنة المالية بمبلغ {netPL:N2}"
                    });

                    plAccount.PreCredit = (plAccount.PreCredit ?? 0) + (double)netPL;
                }
                else
                {
                    var loss = Math.Abs(netPL);
                    closingDetails.Add(new DailyRestrictionDetail
                    {
                        AccountId = plAccount.Id,
                        Debit = loss,
                        Credit = 0,
                        CostCenterId = plAccount.CostCenterId,
                        Note = $"إثبات صافي خسارة السنة المالية بمبلغ {loss:N2}"
                    });

                    plAccount.PreDebit = (plAccount.PreDebit ?? 0) + (double)loss;
                }

                _unitOfWork.Repository<AccountTree>().Update(plAccount);
            }

            // =============================
            // 6) حفظ قيد الإقفال
            // =============================
            var closingEntry = new DailyRestriction
            {
                RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                RestrictionDate = fyEnd,
                RestrictionType = RestrictionTypes.CompoundEntry,
                AccountingGuidance = AccountingGuidances.ClosingEntry,
                Description = $"قيد إقفال السنة المالية المنتهية في {latestFiscalYear.EndDate}",
                IsPosted = true,
                PostedDate = DateTime.UtcNow,
                Details = closingDetails
            };

            _unitOfWork.Repository<DailyRestriction>().AddAsync(closingEntry);

            latestFiscalYear.Status = FiscalYearStatus.Close;
            _unitOfWork.Repository<FiscalYear>().Update(latestFiscalYear);

            await _unitOfWork.CompleteAsync(cancellationToken);

            // =========================================================
            // 🔥🔥 مهم جداً 🔥🔥
            // إعادة تحميل الحسابات بعد تعديل 204 وقيد الإقفال
            // =========================================================
            accounts = await _unitOfWork.Repository<AccountTree>()
                .Query(x => !x.IsDeleted && x.IsActive)
                .ToListAsync(cancellationToken);

            // ==========================
            // 7) إنشاء السنة الجديدة
            // ==========================
            var nextFiscalYear = new FiscalYear
            {
                StartDate = latestFiscalYear.EndDate.AddDays(1),
                EndDate = latestFiscalYear.EndDate.AddYears(1),
                Status = FiscalYearStatus.Open,
                IsDeleted = false
            };

            _unitOfWork.Repository<FiscalYear>().AddAsync(nextFiscalYear);
            await _unitOfWork.CompleteAsync(cancellationToken);

            // ==========================
            // 8) قيد الافتتاح
            // ==========================
            var openingDetails = new List<DailyRestrictionDetail>();
            var postingAccounts = accounts
            .Where(x => x.AllowPosting
                        && !x.IsParent
                        && !x.AccountNumber.StartsWith("3")  // استبعاد الإيرادات
                        && !x.AccountNumber.StartsWith("4")  // استبعاد المصروفات
                        && x.AccountNumber != "204"         // استبعاد الأرباح والخسائر
            )
            .OrderBy(x => x.AccountNumber)
            .ToList();


            foreach (var acc in postingAccounts)
            {
                var bal = await GetAccountFinalBalanceAsync(acc.Id, fyEnd);
                if (bal == 0) continue;

                if (bal > 0)
                {
                    openingDetails.Add(new DailyRestrictionDetail
                    {
                        AccountId = acc.Id,
                        Debit = bal,
                        Credit = 0,
                        CostCenterId = acc.CostCenterId,
                        Note = $"رصيد افتتاحي مدين لحساب {acc.NameAR} ({acc.AccountNumber})"
                    });
                }
                else
                {
                    openingDetails.Add(new DailyRestrictionDetail
                    {
                        AccountId = acc.Id,
                        Debit = 0,
                        Credit = Math.Abs(bal),
                        CostCenterId = acc.CostCenterId,
                        Note = $"رصيد افتتاحي دائن لحساب {acc.NameAR} ({acc.AccountNumber})"
                    });
                }
            }

            if (openingDetails.Any())
            {
                var d = openingDetails.Sum(x => x.Debit ?? 0);
                var c = openingDetails.Sum(x => x.Credit ?? 0);

                if (d != c)
                {
                    _logger.LogError($"Opening entry not balanced. Debit={d}, Credit={c}");
                    return ApiResponse<string>.Failure(new ErrorModel(
                        "Opening entry is not balanced. Please review balances before closing.",
                        AppStatusCode.Conflict));
                }

                var openingEntry = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    RestrictionDate = nextFiscalYear.StartDate.ToDateTime(TimeOnly.MinValue),
                    RestrictionType = RestrictionTypes.CompoundEntry,
                    AccountingGuidance = AccountingGuidances.OpeningEntry,
                    Description = $"قيد افتتاح السنة المالية الجديدة ({nextFiscalYear.StartDate})",
                    IsPosted = true,
                    PostedDate = DateTime.UtcNow,
                    Details = openingDetails
                };

                _unitOfWork.Repository<DailyRestriction>().AddAsync(openingEntry);
                await _unitOfWork.CompleteAsync(cancellationToken);
            }

            return ApiResponse<string>.Success(
                new ErrorModel("Fiscal year closed and opening entry created successfully.", AppStatusCode.Success),
                latestFiscalYear.Id.ToString());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during fiscal year closing.");
            return ApiResponse<string>.Failure(new ErrorModel(
                "Fiscal year closing process failed.",
                AppStatusCode.Conflict));
        }
    }

    private async Task<decimal> GetAccountFinalBalanceAsync(int accountId, DateTime untilDate)
    {
        var detailRepo = _unitOfWork.Repository<DailyRestrictionDetail>();

        var movements = await detailRepo
            .Query(x =>
                x.AccountId == accountId &&
                x.DailyRestriction.RestrictionDate <= untilDate &&
                (x.DailyRestriction.IsDeleted == false || x.DailyRestriction.IsDeleted == null))
            .Include(x => x.DailyRestriction)
            .ToListAsync();

        return movements.Sum(x => (x.Debit ?? 0) - (x.Credit ?? 0));
    }

}