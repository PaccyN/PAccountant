namespace Core.Application.DTOs;

/// <summary>
/// Data Transfer Object for overall financial summary
/// </summary>
public class FinancialSummaryDto
{
    public decimal TotalAssets { get; set; }
    public decimal TotalLiabilities { get; set; }
    public decimal NetWorth { get; set; }
    public decimal TotalAccounts { get; set; }
    public Dictionary<string, decimal> AccountBalances { get; set; } = new();
    public Dictionary<string, decimal> AssetValues { get; set; } = new();
    public Dictionary<string, decimal> LiabilityValues { get; set; } = new();
}

/// <summary>
/// Data Transfer Object for budget summary
/// </summary>
public class CategoryBudgetSummaryDto
{
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal MonthlyLimit { get; set; }
    public decimal CurrentMonthSpending { get; set; }
    public decimal RemainingBudget => MonthlyLimit - CurrentMonthSpending;
    public bool IsExceeded => CurrentMonthSpending > MonthlyLimit;
}
