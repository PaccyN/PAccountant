using Core.Application.Abstractions;
using Core.Application.DTOs;
using Core.Domain;

namespace Core.Application.Services;

/// <summary>
/// Service for managing financial reports and summaries
/// </summary>
public interface IFinancialReportService
{
    Task<FinancialSummaryDto> GetFinancialSummaryAsync();
    Task<CategoryBudgetSummaryDto> GetCategoryBudgetSummaryAsync(string categoryId);
    Task<IEnumerable<CategoryBudgetSummaryDto>> GetAllCategoryBudgetsAsync();
    Task<decimal> GetCategorySpendingAsync(string categoryId, DateTime? month = null);
}

/// <summary>
/// Financial report service implementation
/// </summary>
public class FinancialReportService : IFinancialReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public FinancialReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<FinancialSummaryDto> GetFinancialSummaryAsync()
    {
        var accounts = await _unitOfWork.Accounts.GetAllAsync();
        var assets = await _unitOfWork.Assets.GetAllAsync();
        var liabilities = await _unitOfWork.Liabilities.GetAllAsync();

        var totalAssets = assets.Sum(a => a.Balance);
        var totalLiabilities = liabilities.Sum(l => l.Balance);
        var accountBalances = accounts.Sum(a => a.Balance);

        return new FinancialSummaryDto
        {
            TotalAssets = totalAssets + accountBalances,
            TotalLiabilities = totalLiabilities,
            NetWorth = (totalAssets + accountBalances) - totalLiabilities,
            TotalAccounts = accountBalances,
            AccountBalances = accounts.ToDictionary(a => a.Id, a => a.Balance),
            AssetValues = assets.ToDictionary(a => a.Id, a => a.Balance),
            LiabilityValues = liabilities.ToDictionary(l => l.Id, l => l.Balance)
        };
    }

    public async Task<CategoryBudgetSummaryDto> GetCategoryBudgetSummaryAsync(string categoryId)
    {
        var budget = await _unitOfWork.Budgets.GetBudgetByCategoryAsync(categoryId);
        var category = await _unitOfWork.Categories.GetByIdAsync(categoryId);
        var spending = await GetCategorySpendingAsync(categoryId);

        return new CategoryBudgetSummaryDto
        {
            CategoryId = categoryId,
            CategoryName = category?.Name ?? "Unknown",
            MonthlyLimit = budget?.MonthlyLimit ?? 0,
            CurrentMonthSpending = spending
        };
    }

    public async Task<IEnumerable<CategoryBudgetSummaryDto>> GetAllCategoryBudgetsAsync()
    {
        var budgets = await _unitOfWork.Budgets.GetAllAsync();
        var categories = await _unitOfWork.Categories.GetAllAsync();
        var categoryDict = categories.ToDictionary(c => c.Id);

        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var summaries = new List<CategoryBudgetSummaryDto>();
        
        foreach (var budget in budgets)
        {
            var spending = await GetCategorySpendingAsync(budget.CategoryId, now);
            var categoryName = categoryDict.TryGetValue(budget.CategoryId, out var cat) ? cat.Name : "Unknown";

            summaries.Add(new CategoryBudgetSummaryDto
            {
                CategoryId = budget.CategoryId,
                CategoryName = categoryName,
                MonthlyLimit = budget.MonthlyLimit,
                CurrentMonthSpending = spending
            });
        }

        return summaries;
    }

    public async Task<decimal> GetCategorySpendingAsync(string categoryId, DateTime? month = null)
    {
        var now = month ?? DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var transactions = await _unitOfWork.Transactions.GetTransactionsByCategoryAsync(categoryId);
        
        var spending = transactions
            .Where(t => t.Kind == TransactionKind.Expense && t.Date >= monthStart && t.Date <= monthEnd)
            .Sum(t => t.Amount);

        return spending;
    }
}
