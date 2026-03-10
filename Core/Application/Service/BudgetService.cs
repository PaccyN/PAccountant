using Core.Application.Abstractions;
using Core.Domain;

namespace Core.Application.Services;

/// <summary>
/// Service for managing budgets
/// </summary>
public interface IBudgetService
{
    Task<Budget> SetCategoryBudgetAsync(string categoryId, decimal monthlyLimit);
    Task<Budget?> GetCategoryBudgetAsync(string categoryId);
    Task<IEnumerable<Budget>> GetAllBudgetsAsync();
    Task DeleteBudgetAsync(string categoryId);
    Task<bool> IsCategoryBudgetExceededAsync(string categoryId, DateTime? month = null);
}

/// <summary>
/// Budget service implementation
/// </summary>
public class BudgetService : IBudgetService
{
    private readonly IUnitOfWork _unitOfWork;

    public event EventHandler<string>? OnBudgetExceeded;

    public BudgetService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Budget> SetCategoryBudgetAsync(string categoryId, decimal monthlyLimit)
    {
        var budget = await _unitOfWork.Budgets.GetBudgetByCategoryAsync(categoryId);

        if (budget == null)
        {
            budget = new Budget { CategoryId = categoryId, MonthlyLimit = monthlyLimit };
            await _unitOfWork.Budgets.AddAsync(budget);
        }
        else
        {
            budget.MonthlyLimit = monthlyLimit;
            await _unitOfWork.Budgets.UpdateAsync(budget);
        }

        await _unitOfWork.SaveChangesAsync();
        return budget;
    }

    public async Task<Budget?> GetCategoryBudgetAsync(string categoryId)
    {
        return await _unitOfWork.Budgets.GetBudgetByCategoryAsync(categoryId);
    }

    public async Task<IEnumerable<Budget>> GetAllBudgetsAsync()
    {
        return await _unitOfWork.Budgets.GetAllAsync();
    }

    public async Task DeleteBudgetAsync(string categoryId)
    {
        await _unitOfWork.Budgets.DeleteAsync(categoryId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> IsCategoryBudgetExceededAsync(string categoryId, DateTime? month = null)
    {
        var budget = await _unitOfWork.Budgets.GetBudgetByCategoryAsync(categoryId);
        if (budget == null)
            return false;

        var now = month ?? DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var transactions = await _unitOfWork.Transactions.GetTransactionsByCategoryAsync(categoryId);
        var monthSpending = transactions
            .Where(t => t.Kind == TransactionKind.Expense && t.Date >= monthStart && t.Date <= monthEnd)
            .Sum(t => t.Amount);

        if (monthSpending > budget.MonthlyLimit)
        {
            OnBudgetExceeded?.Invoke(this, categoryId);
            return true;
        }

        return false;
    }
}
