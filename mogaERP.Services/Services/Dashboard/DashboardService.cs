using Microsoft.EntityFrameworkCore;
using mogaERP.Domain.Contracts.Dashboard;
using mogaERP.Domain.Contracts.Reports;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.Dashboard;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ========================= الإيرادات =========================
        public async Task<decimal> GetTotalRevenuesAsync(CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var revenueDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("3"))
                .Select(d => (d.Credit ?? 0m) - (d.Debit ?? 0m))
                .Where(amount => amount != 0);

            return revenueDetails.Sum();
        }


        // ========================= المصروفات =========================
        public async Task<decimal> GetTotalExpensesAsync(CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var expenseDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("4"))
                .Select(d => Math.Abs((d.Debit ?? 0m) - (d.Credit ?? 0m)))
                .Where(amount => amount != 0);

            return expenseDetails.Sum();
        }

        // ========================= صافي الأرباح =========================
        public async Task<decimal> GetNetProfitAsync(CancellationToken cancellationToken = default)
        {
            var totalRevenues = await GetTotalRevenuesAsync(cancellationToken);
            var totalExpenses = await GetTotalExpensesAsync(cancellationToken);
            return totalRevenues - totalExpenses;
        }


        public async Task<MonthlyCashFlowDto> GetMonthlyCashFlowAsync(CancellationToken cancellationToken = default)
        {
            var currentYear = DateTime.Now.Year;
            var months = Enumerable.Range(1, 12)
                .Select(m => new DateTime(currentYear, m, 1))
                .ToList();

            var incomes = new List<decimal>();
            var expenses = new List<decimal>();

            foreach (var month in months)
            {
                var monthRevenues = await GetTotalRevenuesByMonthAsync(month.Month, currentYear, cancellationToken);
                var monthExpenses = await GetTotalExpensesByMonthAsync(month.Month, currentYear, cancellationToken);
                incomes.Add(monthRevenues);
                expenses.Add(monthExpenses);
            }

            return new MonthlyCashFlowDto
            {
                Months = months.Select(m => m.ToString("MMMM", new CultureInfo("ar"))).ToList(),
                Incomes = incomes,
                Expenses = expenses
            };
        }

        public async Task<decimal> GetTotalRevenuesByMonthAsync(int month, int year, CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted
                            && d.DailyRestriction.RestrictionDate.HasValue
                            && d.DailyRestriction.RestrictionDate.Value.Month == month
                            && d.DailyRestriction.RestrictionDate.Value.Year == year)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var revenueDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("3"))
                .Select(d => (d.Credit ?? 0m) - (d.Debit ?? 0m))
                .Where(amount => amount != 0);

            return revenueDetails.Sum();
        }

        public async Task<decimal> GetTotalExpensesByMonthAsync(int month, int year, CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted
                            && d.DailyRestriction.RestrictionDate.HasValue
                            && d.DailyRestriction.RestrictionDate.Value.Month == month
                            && d.DailyRestriction.RestrictionDate.Value.Year == year)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var expenseDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("4"))
                .Select(d => Math.Abs((d.Debit ?? 0m) - (d.Credit ?? 0m)))
                .Where(amount => amount != 0);

            return expenseDetails.Sum();
        }


        public async Task<List<decimal>> GetMonthlyProfitGrowthAsync(CancellationToken cancellationToken = default)
        {
            var monthlyCashFlow = await GetMonthlyCashFlowAsync(cancellationToken);
            var profits = monthlyCashFlow.Incomes.Zip(monthlyCashFlow.Expenses, (inc, exp) => inc - exp).ToList();

            var growthRates = new List<decimal>();
            for (int i = 0; i < profits.Count; i++)
            {
                if (i == 0)
                    growthRates.Add(0);
                else
                {
                    var previous = profits[i - 1] != 0 ? profits[i - 1] : 1;
                    var growth = ((profits[i] - profits[i - 1]) / Math.Abs(previous)) * 100;
                    growthRates.Add(Math.Round(growth, 1));
                }
            }
            return growthRates;
        }


        // هامش الربح

        public async Task<decimal> GetTotalProfitMarginAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                    .Query(x => !x.DailyRestriction.IsDeleted &&
                                (x.Account.AccountNumber.StartsWith("3") || x.Account.AccountNumber.StartsWith("4")))
                    .Include(x => x.Account)
                    .Include(x => x.DailyRestriction)
                    .ToListAsync(cancellationToken);

               
                var totalRevenue = details
                    .Where(d => d.Account.AccountNumber.StartsWith("3"))
                    .Sum(d => (d.Credit ?? 0) - (d.Debit ?? 0));

               
                var totalExpenses = details
                    .Where(d => d.Account.AccountNumber.StartsWith("4"))
                    .Sum(d => Math.Abs((d.Debit ?? 0) - (d.Credit ?? 0)));

                if (totalRevenue == 0) return 0m; 

                
                var profitMargin = (totalRevenue - totalExpenses) / totalRevenue * 100;

                return Math.Round(profitMargin, 2);
            }
            catch (Exception ex)
            {
                return 0m;
            }
        }


        //ManufacturingOrdersCount
        public async Task<int> GetManufacturingOrdersCountAsync(CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.Repository<ManufacturingOrder>()
                .CountAsync(m => !m.IsDeleted, cancellationToken);
        }

        //CustomerCount
        public async Task<int> GetCustomersCountAsync(CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.Repository<Customer>()
                .CountAsync(c => !c.IsDeleted, cancellationToken);
        }

        // ==================== عدد العملاء لكل شهر ====================
        public async Task<List<int>> GetCustomersCountByMonthAsync(CancellationToken cancellationToken = default)
        {
            var currentYear = DateTime.Now.Year;
            var result = new List<int>();

            for (int month = 1; month <= 12; month++)
            {
                var count = await _unitOfWork.Repository<Customer>()
                    .CountAsync(c =>
                        !c.IsDeleted &&
                        c.CreatedOn.Year == currentYear &&
                        c.CreatedOn.Month == month,
                        cancellationToken);

                result.Add(count);
            }

            return result;
        }

        // ==================== معدل نمو العملاء الشهري ====================
        public async Task<List<decimal>> GetMonthlyCustomersGrowthAsync(CancellationToken cancellationToken = default)
        {
            var monthlyCounts = await GetCustomersCountByMonthAsync(cancellationToken);
            var growthRates = new List<decimal>();

            for (int i = 0; i < monthlyCounts.Count; i++)
            {
                if (i == 0)
                {
                    growthRates.Add(0); 
                }
                else
                {
                    var prev = monthlyCounts[i - 1];
                    decimal growth;

                    if (prev == 0)
                        growth = monthlyCounts[i]; 
                    else
                        growth = ((monthlyCounts[i] - prev) / (decimal)prev) * 100;

                    
                    if (growth < 0)
                        growth = 0;

                    growthRates.Add(Math.Round(growth, 1));
                }
            }

            return growthRates;
        }







    }
}
