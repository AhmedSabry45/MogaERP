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
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            _logger.LogInformation("Starting fiscal year closing process...");

            // ========== 1) Get Latest Fiscal Year ==========
            var latestFiscalYear = await _unitOfWork.Repository<FiscalYear>()
                .Query(x => !x.IsDeleted)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (latestFiscalYear == null)
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "No fiscal year found.");

            if (latestFiscalYear.Status == FiscalYearStatus.Close)
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "Fiscal year already closed.");

            var fyStart = latestFiscalYear.StartDate.ToDateTime(TimeOnly.MinValue);
            var fyEnd = latestFiscalYear.EndDate.ToDateTime(TimeOnly.MaxValue);

            // ========== 2) Post all unposted entries ==========
            var unposted = await _unitOfWork.Repository<DailyRestriction>()
                .Query(x => !x.IsDeleted && !x.IsPosted && x.RestrictionDate >= fyStart && x.RestrictionDate <= fyEnd)
                .ToListAsync(cancellationToken);

            foreach (var r in unposted)
            {
                r.IsPosted = true;
                r.PostedDate = DateTime.UtcNow;
                _unitOfWork.Repository<DailyRestriction>().Update(r);
            }

            if (unposted.Any())
                await _unitOfWork.CompleteAsync();

            // ========== 3) Load Accounts ==========
            var accounts = await _unitOfWork.Repository<AccountTree>()
                .Query(x => !x.IsDeleted && x.IsActive)
                .ToListAsync();

            var revenueAccounts = accounts.Where(x => x.AllowPosting && x.AccountNumber.StartsWith("3")).ToList();
            var expenseAccounts = accounts.Where(x => x.AllowPosting && x.AccountNumber.StartsWith("4")).ToList();
            var plAccount = accounts.FirstOrDefault(x => x.AccountNumber == "204");

            if (plAccount == null)
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "Account 204 not found.");

            // ========== 4) Build Closing Entry ==========
            var closingDetails = new List<DailyRestrictionDetail>();
            decimal totalRevenues = 0;
            decimal totalExpenses = 0;

            foreach (var acc in revenueAccounts)
            {
                var bal = await GetFiscalYearBalanceAsync(acc.Id, fyStart, fyEnd);
                if (bal == 0) continue;

                var amount = Math.Abs(bal);
                totalRevenues += amount;

                closingDetails.Add(new DailyRestrictionDetail
                {
                    AccountId = acc.Id,
                    Debit = amount,
                    Credit = 0,
                    Note = $"إقفال الإيراد {acc.NameAR}"
                });
            }

            foreach (var acc in expenseAccounts)
            {
                var bal = await GetFiscalYearBalanceAsync(acc.Id, fyStart, fyEnd);
                if (bal == 0) continue;

                var amount = Math.Abs(bal);
                totalExpenses += amount;

                closingDetails.Add(new DailyRestrictionDetail
                {
                    AccountId = acc.Id,
                    Debit = 0,
                    Credit = amount,
                    Note = $"إقفال المصروف {acc.NameAR}"
                });
            }

            var netPL = totalRevenues - totalExpenses;

            // Add profit/loss to account 204
            if (netPL != 0)
            {
                closingDetails.Add(new DailyRestrictionDetail
                {
                    AccountId = plAccount.Id,
                    Debit = netPL < 0 ? Math.Abs(netPL) : 0,
                    Credit = netPL > 0 ? netPL : 0,
                    Note = "إثبات صافي الربح/الخسارة"
                });
            }

            var closingEntry = new DailyRestriction
            {
                RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(),
                RestrictionDate = fyEnd,
                RestrictionType = RestrictionTypes.CompoundEntry,
                AccountingGuidance = AccountingGuidances.ClosingEntry,
                IsPosted = true,
                PostedDate = fyEnd,
                Description = "قيد إقفال السنة المالية",
                Details = closingDetails
            };

            await _unitOfWork.Repository<DailyRestriction>().AddAsync(closingEntry);
            await _unitOfWork.CompleteAsync();

            // Mark FY Closed
            latestFiscalYear.Status = FiscalYearStatus.Close;
            _unitOfWork.Repository<FiscalYear>().Update(latestFiscalYear);
            await _unitOfWork.CompleteAsync();

            // ========== 5) Create Next Fiscal Year ==========
            var nextFiscalYear = new FiscalYear
            {
                StartDate = latestFiscalYear.EndDate.AddDays(1),
                EndDate = latestFiscalYear.EndDate.AddYears(1),
                Status = FiscalYearStatus.Open
            };

            await _unitOfWork.Repository<FiscalYear>().AddAsync(nextFiscalYear);
            await _unitOfWork.CompleteAsync();

            // ========== 6) Build Opening Entry ==========
            var openingDetails = new List<DailyRestrictionDetail>();

            var openingAccounts = accounts
                .Where(x => x.AllowPosting && !x.AccountNumber.StartsWith("3") && !x.AccountNumber.StartsWith("4"))
                .ToList();

            foreach (var acc in openingAccounts)
            {
                var bal = await GetFiscalYearBalanceAsync(acc.Id, fyStart, fyEnd);
                if (bal == 0) continue;

                openingDetails.Add(new DailyRestrictionDetail
                {
                    AccountId = acc.Id,
                    Debit = bal > 0 ? bal : 0,
                    Credit = bal < 0 ? Math.Abs(bal) : 0,
                    Note = $"رصيد افتتاحي {acc.NameAR}"
                });
            }

            var dr = openingDetails.Sum(x => x.Debit ?? 0);
            var cr = openingDetails.Sum(x => x.Credit ?? 0);

            if (dr != cr)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed,
                    $"Opening not balanced: DR={dr}, CR={cr}");
            }

            var openingEntry = new DailyRestriction
            {
                RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(),
                RestrictionDate = nextFiscalYear.StartDate.ToDateTime(TimeOnly.MinValue),
                PostedDate = nextFiscalYear.StartDate.ToDateTime(TimeOnly.MinValue),  // VERY IMPORTANT
                RestrictionType = RestrictionTypes.CompoundEntry,
                AccountingGuidance = AccountingGuidances.OpeningEntry,
                Description = "قيد افتتاح السنة المالية",
                IsPosted = true,
                Details = openingDetails
            };

            await _unitOfWork.Repository<DailyRestriction>().AddAsync(openingEntry);
            await _unitOfWork.CompleteAsync();

            await _unitOfWork.CommitTransactionAsync();

            return ApiResponse<string>.Success(AppErrors.Success, "Fiscal year closed and opening entry created successfully.");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Error closing fiscal year.");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed, "Fiscal year closing failed.");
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

    private async Task<decimal> GetFiscalYearBalanceAsync(int accountId, DateTime fyStart, DateTime fyEnd)
    {
        var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
            .Query(x =>
                x.AccountId == accountId &&
                x.DailyRestriction.RestrictionDate >= fyStart &&
                x.DailyRestriction.RestrictionDate <= fyEnd &&
                (x.DailyRestriction.IsDeleted == false || x.DailyRestriction.IsDeleted == null))
            .Include(x => x.DailyRestriction)
            .ToListAsync();

        return details.Sum(x => (x.Debit ?? 0) - (x.Credit ?? 0));
    }

}