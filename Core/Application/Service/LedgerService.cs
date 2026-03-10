using Core.Domain;
namespace Core.Application;

public class BudgetExceededEventArgs : EventArgs
{
    public string CategoryId { get; init; } = string.Empty;
    public decimal TotalThisMonth { get; init; }
    public decimal Limit { get; init; }
}

public interface ILedgerServices
{
    event EventHandler? OnChanged;
    event EventHandler<BudgetExceededEventArgs>? OnBudgetExceeded;

    decimal TotalValue { get; }
    decimal NetWorth { get; }

    void RecalculateBalances();
    (bool ok, string? warning) AddTransaction(Transaction tx);  
    
}

public class LedgerService:ILedgerServices
{
    private readonly IStore _store; // Now using the interface

    public LedgerService(IStore store) // Dependency Injection
    {
        _store = store;
    }
    // ... rest of your code
    public event EventHandler? OnChanged;
   public event EventHandler<BudgetExceededEventArgs>? OnBudgetExceeded;

    public decimal TotalValue => _store.Accounts.Values.Sum(a => a.Balance) + _store.Assets.Values.Sum(x => x.Balance) + _store.Liabilities.Values.Sum(l => l.Balance * 0); // liabilities counted separately

    public decimal NetWorth => TotalValue - _store.Liabilities.Values.Sum(l => l.Balance);

    public void RecalculateBalances()
    {
        // Reset
        foreach (var a in _store.Accounts.Values) { a.Balance = 0m; }
        foreach (var asst in _store.Assets.Values) { asst.Balance = 0m; }
        foreach (var li in _store.Liabilities.Values) { li.Balance = 0m; }

        // Apply transactions in order
        foreach (var tx in _store.Transactions.OrderBy(t => t.Date))
        {
            // double-entry: when cash leaves an account, subtract
            if (!string.IsNullOrEmpty(tx.FromAccountId) && _store.Accounts.TryGetValue(tx.FromAccountId, out var from))
            {
                from.Balance -= tx.Amount;
                from.Transactions.Add(tx);
            }

            if (!string.IsNullOrEmpty(tx.ToAccountId) && _store.Accounts.TryGetValue(tx.ToAccountId, out var to))
            {
                to.Balance += tx.Amount;
                to.Transactions.Add(tx);
            }

            // Kind-specific handling
            switch (tx.Kind)
            {
                case TransactionKind.LoanGiven:
                    // cash must leave an account and loan asset increases
                    var loan = new Asset { Name = $"Loan to {tx.Note}", Balance = tx.Amount };
                    _store.Assets[loan.Id] = loan;
                    break;
                case TransactionKind.LoanRepayment:
                    // reduce loan assets (find any asset with matching note)
                    var found = _store.Assets.Values.FirstOrDefault(a => a.Name.Contains(tx.Note));
                    if (found != null) found.Balance -= tx.Amount;
                    break;
                case TransactionKind.DebtRepayment:
                    // reduce liability
                    var li = _store.Liabilities.Values.FirstOrDefault(x => tx.Note.Contains(x.Name));
                    if (li != null) li.Balance -= tx.Amount;
                    break;
            }
        }

        OnChanged?.Invoke(this, EventArgs.Empty);
    }

    public (bool ok, string? warning) AddTransaction(Transaction tx)
    {
        // enforce double-entry: if LoanGiven, ensure FromAccountId provided
        if (tx.Kind == TransactionKind.LoanGiven && string.IsNullOrEmpty(tx.FromAccountId))
            return (false, "LoanGiven must withdraw cash from an account.");

        if ((tx.Kind == TransactionKind.DebtRepayment || tx.Kind == TransactionKind.LoanRepayment) && string.IsNullOrEmpty(tx.FromAccountId))
            return (false, "Repayments must withdraw cash from an account.");

        // Add transaction
        _store.Transactions.Add(tx);

        // Recalculate balances from full history to avoid drift
        RecalculateBalances();

        // Budget guardrail: compute total spending for current month per category
        if (tx.Kind == TransactionKind.Expense && !string.IsNullOrEmpty(tx.CategoryId))
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var totalThisMonth = _store.Transactions
                .Where(t => t.Kind == TransactionKind.Expense && t.CategoryId == tx.CategoryId && t.Date >= monthStart)
                .Sum(t => t.Amount);

            var budget = _store.Budgets.FirstOrDefault(b => b.CategoryId == tx.CategoryId);
            if (budget != null && totalThisMonth > budget.MonthlyLimit)
            {
                OnBudgetExceeded?.Invoke(this, new BudgetExceededEventArgs { CategoryId = tx.CategoryId, TotalThisMonth = totalThisMonth, Limit = budget.MonthlyLimit });
                return (true, $"Budget exceeded for category {tx.CategoryId}: {totalThisMonth} > {budget.MonthlyLimit}");
            }
        }

        return (true, null);
    }
}
