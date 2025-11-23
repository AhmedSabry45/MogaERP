using Microsoft.EntityFrameworkCore;
using mogaERP.Domain.Contracts.AccountingModule.AdditionNotice;
using mogaERP.Domain.Contracts.AccountingModule.DebitNotice;
using mogaERP.Domain.Contracts.AccountingModule.DispensePermission;
using mogaERP.Domain.Contracts.AccountingModule.SupplyReceipt;
using mogaERP.Domain.Contracts.Reports;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.Reports;

namespace mogaERP.Services.Services.Reports
{
    public class ProfitsLossesReportService : IProfitsLossesReportService

    {
        private readonly IUnitOfWork _unitOfWork;

        public ProfitsLossesReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ProfitLossItemDto>> GetProfitsAsync(int year, int month, CancellationToken cancellationToken = default)
        {
            var additionRepo = _unitOfWork.Repository<AdditionNotice>();
            var supplyRepo = _unitOfWork.Repository<SupplyReceipt>();
            var additions = await additionRepo
                .Query(x => !x.IsDeleted
                            && x.Date.HasValue
                            && x.Date.Value.Year == year
                            && x.Date.Value.Month == month)
                .Select(x => new ProfitLossItemDto
                {
                    AccountName = x.Account != null ? x.Account.NameAR : "حساب غير محدد",
                    Date = x.Date,
                    Amount = x.Amount,
                    Notes = x.Notes
                })
                .ToListAsync(cancellationToken);

            var supplies = await supplyRepo
                .Query(x => !x.IsDeleted
                            && x.Date.HasValue
                            && x.Date.Value.Year == year
                            && x.Date.Value.Month == month)
                .Select(x => new ProfitLossItemDto
                {
                    AccountName = x.Account != null ? x.Account.NameAR : "حساب غير محدد",
                    Date = x.Date,
                    Amount = x.Amount,
                    Notes = x.Description
                })
                .ToListAsync(cancellationToken);

            return additions.Concat(supplies).ToList();
        }


        public async Task<List<ProfitLossItemDto>> GetLossesAsync(int year, int month, CancellationToken cancellationToken = default)
        {
            var debitRepo = _unitOfWork.Repository<DebitNotice>();
            var dispenseRepo = _unitOfWork.Repository<DispensePermission>();

            var debits = await debitRepo
                    .Query(x => !x.IsDeleted
                && x.Date.HasValue
                && x.Date.Value.Year == year
                && x.Date.Value.Month == month)
                .Select(x => new ProfitLossItemDto
                {
                    AccountName = x.Account != null ? x.Account.NameAR : "حساب غير محدد",
                    Date = x.Date,
                    Amount = x.Amount,
                    Notes = x.Notes
                })
                .ToListAsync(cancellationToken);

            var dispenses = await dispenseRepo
                    .Query(x => !x.IsDeleted
                && x.Date.HasValue
                && x.Date.Value.Year == year
                && x.Date.Value.Month == month)
                .Select(x => new ProfitLossItemDto
                {
                    AccountName = x.Account != null ? x.Account.NameAR : "حساب غير محدد",
                    Date = x.Date,
                    Amount = x.Amount,
                    Notes = x.Notes
                })
                .ToListAsync(cancellationToken);

            return debits.Concat(dispenses).ToList();
        }

        public async Task<decimal> GetCostOfGoodsSoldAsync(int year, int month, CancellationToken cancellationToken = default)
        {
            var issueRepo = _unitOfWork.Repository<MaterialIssuePermission>();


           var total = await issueRepo
           .Query(x => !x.IsDeleted
                && x.PermissionDate.HasValue
                && x.PermissionDate.Value.Year == year
                && x.PermissionDate.Value.Month == month
                && x.Type == MaterialIssueType.Sales)
    .SelectMany(x => x.Items)
    .SumAsync(i => i.Quantity * i.Item.AverageCost, cancellationToken);

            return total;
        }
        public async Task<ProfitLossReportDto> GetProfitLossReportAsync(int year, int month, CancellationToken cancellationToken = default)
        {
            var fromDate = new DateTime(year, month, 1);
            var toDate = fromDate.AddMonths(1).AddDays(-1);

            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d =>
                            !d.DailyRestriction.IsDeleted &&
                            d.DailyRestriction.RestrictionDate.HasValue
                            && d.DailyRestriction.RestrictionDate.Value >= fromDate
                            && d.DailyRestriction.RestrictionDate.Value <= toDate)
            .Include(d => d.Account)           
            .Include(d => d.DailyRestriction) 
            .ToListAsync(cancellationToken);

            var revenueDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("3"))
                .Select(d => new ProfitLossItemDto
                {
                    AccountName = d.Account!.NameAR,
                    Date = d.DailyRestriction.RestrictionDate,
                    Amount = (d.Credit ?? 0m) - (d.Debit ?? 0m)
                })
                .Where(x => x.Amount != 0)
                .ToList();

            var expenseDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("4"))
                .Select(d => new ProfitLossItemDto
                {
                    AccountName = d.Account!.NameAR,
                    Date = d.DailyRestriction.RestrictionDate,
                    Amount = Math.Abs((d.Debit ?? 0m) - (d.Credit ?? 0m)),
                })
                .Where(x => x.Amount != 0)
                .ToList();

            var costOfGoods = await GetCostOfGoodsSoldAsync(year, month, cancellationToken);

            var groupedRevenues = revenueDetails
                .GroupBy(x => x.AccountName)
                .Select(g => new SummaryItemDto
                {
                    AccountName = g.Key,
                    TotalAmount = g.Sum(x => x.Amount)
                })
                .ToList();

            var groupedExpenses = expenseDetails
                .GroupBy(x => x.AccountName)
                .Select(g => new SummaryItemDto
                {
                    AccountName = g.Key,
                    TotalAmount = g.Sum(x => x.Amount)
                })
                .ToList();

            var report = new ProfitLossReportDto
            {
                Revenues = groupedRevenues,
                Expenses = groupedExpenses,
                CostOfGoodsSold = costOfGoods,
                RevenuesDetails = revenueDetails,
                ExpensesDetails = expenseDetails
            };

            Console.WriteLine($"[DEBUG] TotalRevenues: {report.TotalRevenues}, TotalExpenses: {report.TotalExpenses}, COGS: {report.CostOfGoodsSold}, Gross: {report.GrossProfit}, Net: {report.NetProfit}");

            return report;
        }

    }
}
