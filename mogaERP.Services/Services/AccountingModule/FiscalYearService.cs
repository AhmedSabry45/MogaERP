using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.AccountingModule.FiscalYear;
using mogaERP.Domain.Interfaces.AccountingModule;

namespace mogaERP.Services.Services.AccountingModule;
public class FiscalYearService(IUnitOfWork unitOfWork, ILogger<FiscalYearService> logger) : IFiscalYearService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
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
            _logger.LogInformation("⏳ Starting fiscal year closing process...");

            // 1️⃣ Get latest fiscal year
            var latestFiscalYear = await _unitOfWork.Repository<FiscalYear>()
                .Query(x => !x.IsDeleted)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            _logger.LogInformation($"Latest fiscal year ID: {(latestFiscalYear != null ? latestFiscalYear.Id : "Not found")}");

            if (latestFiscalYear == null)
            {
                _logger.LogWarning("No fiscal year found to close.");
                return ApiResponse<string>.Failure(new ErrorModel(
                    "No fiscal year found to close.",
                    AppStatusCode.Conflict));
            }

            // 2️⃣ Check unposted daily restrictions
            _logger.LogInformation("🔍 Checking for unposted daily restrictions...");
            var hasUnpostedDailyRestrictions = await _unitOfWork.Repository<DailyRestriction>()
                .Query(x => !x.IsDeleted
                            && x.RestrictionDate.HasValue
                            && x.RestrictionDate.Value.Year >= latestFiscalYear.StartDate.Year
                            && x.RestrictionDate.Value.Year <= latestFiscalYear.EndDate.Year
                            && !x.IsPosted)
                .AnyAsync(cancellationToken);

            _logger.LogInformation($"Has unposted daily restrictions? {hasUnpostedDailyRestrictions}");

            if (hasUnpostedDailyRestrictions)
            {
                _logger.LogWarning("There are unposted daily restrictions. Aborting closing process.");
                return ApiResponse<string>.Failure(new ErrorModel(
                    "Please post all daily restrictions before closing the fiscal year.",
                    AppStatusCode.Conflict));
            }

            // 3️⃣ Check treasury open movements
            _logger.LogInformation("🔍 Checking for unclosed treasury movements...");
            var hasOpenTreasuryMovements = await _unitOfWork.Repository<TreasuryMovement>()
                .Query(x => !x.IsDeleted && !x.IsClosed)
                .AnyAsync(cancellationToken);

            _logger.LogInformation($"Has open treasury movements? {hasOpenTreasuryMovements}");

            if (hasOpenTreasuryMovements)
            {
                _logger.LogWarning("There are open treasury movements. Aborting closing process.");
                return ApiResponse<string>.Failure(new ErrorModel(
                    "Please close all treasury movements before closing the fiscal year.",
                    AppStatusCode.Conflict));
            }

            // 4️⃣ Check fiscal year already closed
            _logger.LogInformation("🔍 Checking fiscal year status...");
            _logger.LogInformation($"Current fiscal year status: {latestFiscalYear.Status}");

            if (latestFiscalYear.Status == FiscalYearStatus.Close)
            {
                _logger.LogWarning("Fiscal year already closed.");
                return ApiResponse<string>.Failure(new ErrorModel(
                    "Latest fiscal year is already closed.",
                    AppStatusCode.Conflict));
            }

            // ✅ Checks passed: start PL calculation
            _logger.LogInformation("✅ All checks passed. Starting Profit/Loss calculation...");

            // 5️⃣ Load account tree
            var accounts = await _unitOfWork.Repository<AccountTree>()
                .Query(x => !x.IsDeleted)
                .ToListAsync(cancellationToken);

            _logger.LogInformation($"Total accounts loaded: {accounts.Count}");

            double totalRevenues = 0;
            double totalExpenses = 0;

            // Recursive function to calculate balance with detailed logging
            double CalcBalance(AccountTree acc)
            {
                if (!acc.IsParent && acc.AllowPosting)
                {
                    double debit = acc.PreDebit ?? 0;
                    double credit = acc.PreCredit ?? 0;
                    double balance = debit - credit;

                    _logger.LogInformation(
                        $"🧾 Account {acc.AccountNumber} ({acc.NameAR}) - Debit = {debit}, Credit = {credit}, Balance = {balance}"
                    );

                    return balance;
                }

                double sum = 0;
                var children = accounts.Where(x => x.ParentAccountId == acc.Id).ToList();
                _logger.LogInformation($"📂 Account {acc.AccountNumber} ({acc.NameAR}) has {children.Count} children. Summing their balances...");

                foreach (var child in children)
                {
                    sum += CalcBalance(child);
                }

                _logger.LogInformation($"📌 Total balance for account {acc.AccountNumber} ({acc.NameAR}) = {sum}");
                return sum;
            }

            // 6️⃣ Sum revenues (root accounts starting with 3)
            _logger.LogInformation("💰 Calculating total revenues...");
            var revenueRoots = accounts.Where(x => x.ParentAccountId == null && x.AccountNumber.StartsWith("3")).ToList();

            _logger.LogInformation($"Revenue root accounts found: {revenueRoots.Count}");

            foreach (var root in revenueRoots)
            {
                totalRevenues += CalcBalance(root);
            }

            _logger.LogInformation($"✅ Final total revenues = {totalRevenues}");

            // 7️⃣ Sum expenses (root accounts starting with 4)
            _logger.LogInformation("📉 Calculating total expenses...");
            var expenseRoots = accounts.Where(x => x.ParentAccountId == null && x.AccountNumber.StartsWith("4")).ToList();

            _logger.LogInformation($"Expense root accounts found: {expenseRoots.Count}");

            foreach (var root in expenseRoots)
            {
                totalExpenses += CalcBalance(root);
            }

            _logger.LogInformation($"✅ Final total expenses = {totalExpenses}");

            // 8️⃣ Net profit or loss
            double netProfitOrLoss = totalRevenues - totalExpenses;
            _logger.LogInformation($"🧮 Net Profit/Loss = {netProfitOrLoss}");

            // 9️⃣ Post result to account 204
            _logger.LogInformation("🔎 Locating account 204 for posting P/L result...");
            var plAccount = accounts.FirstOrDefault(x => x.AccountNumber == "204");

            if (plAccount == null)
            {
                _logger.LogError("Account 204 not found in account tree!");
            }
            else
            {
                if (netProfitOrLoss >= 0)
                {
                    plAccount.PreDebit = netProfitOrLoss;
                    _logger.LogInformation($"✅ Profit posted to 204 (Debit) = {netProfitOrLoss}");
                }
                else
                {
                    plAccount.PreCredit = Math.Abs(netProfitOrLoss);
                    _logger.LogInformation($"✅ Loss posted to 204 (Credit) = {Math.Abs(netProfitOrLoss)}");
                }

                _unitOfWork.Repository<AccountTree>().Update(plAccount);
                await _unitOfWork.CompleteAsync(cancellationToken);
                _logger.LogInformation("💾 Profit/Loss saved successfully.");
            }

            // 🔚 Close the fiscal year
            _logger.LogInformation("🔒 Closing the fiscal year...");
            latestFiscalYear.Status = FiscalYearStatus.Close;
            _unitOfWork.Repository<FiscalYear>().Update(latestFiscalYear);
            await _unitOfWork.CompleteAsync(cancellationToken);
            _logger.LogInformation("🎉 Fiscal year closed successfully!");

            return ApiResponse<string>.Success(
                new ErrorModel("Fiscal year closed and Profit/Loss recorded successfully.", AppStatusCode.Success),
                latestFiscalYear.Id.ToString()
            );
        }
        catch (Exception ex)
        {
            _logger.LogError($"💥 Error during fiscal year closing: {ex.Message}");
            return ApiResponse<string>.Failure(new ErrorModel(
                "Fiscal year closing process failed.",
                AppStatusCode.Conflict));
        }
    }


}




