using Core.Domain;
using Core.Domain.Entities;
using Domain.Entities;

namespace Core.Application.Abstractions;

/// <summary>
/// Generic repository interface for aggregate roots
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(string id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(string id);
}

/// <summary>
/// Account-specific repository with custom queries
/// </summary>
public interface IAccountRepository : IRepository<Account>
{
    Task<IEnumerable<Account>> GetAccountsByTypeAsync(string type);
}

/// <summary>
/// Asset-specific repository with custom queries
/// </summary>
public interface IAssetRepository : IRepository<Asset>
{
    Task<decimal> GetTotalAssetsAsync();
}

/// <summary>
/// Liability-specific repository with custom queries
/// </summary>
public interface ILiabilityRepository : IRepository<Liability>
{
    Task<decimal> GetTotalLiabilitiesAsync();
}

/// <summary>
/// Transaction repository with custom queries
/// </summary>
public interface ITransactionRepository : IRepository<Transaction>
{
    Task<IEnumerable<Transaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Transaction>> GetTransactionsByCategoryAsync(string categoryId);
    Task<IEnumerable<Transaction>> GetTransactionsByAccountAsync(string accountId);
}

/// <summary>
/// Category repository
/// </summary>
public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetByNameAsync(string name);
}

/// <summary>
/// Budget repository
/// </summary>
public interface IBudgetRepository : IRepository<Budget>
{
    Task<Budget?> GetBudgetByCategoryAsync(string categoryId);
}

/// <summary>
/// User repository
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}

/// <summary>
/// Loan repository
/// </summary>
public interface ILoanRepository : IRepository<Loan>
{
    Task<IEnumerable<Loan>> GetLoansByStatusAsync(string status);
}

/// <summary>
/// LoanRepayment repository
/// </summary>
public interface ILoanRepaymentRepository : IRepository<LoanRepayment>
{
    Task<IEnumerable<LoanRepayment>> GetRepaymentsByLoanIdAsync(string loanId);
}

/// <summary>
/// Currency repository
/// </summary>
public interface ICurrencyRepository : IRepository<Currency>
{
    Task<Currency?> GetByCodeAsync(string code);
}

/// <summary>
/// Unit of Work pattern for coordinating repositories
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    IAccountRepository Accounts { get; }
    IAssetRepository Assets { get; }
    ILiabilityRepository Liabilities { get; }
    ITransactionRepository Transactions { get; }
    ICategoryRepository Categories { get; }
    IBudgetRepository Budgets { get; }
    IUserRepository Users { get; }
    ILoanRepository Loans { get; }
    ILoanRepaymentRepository LoanRepayments { get; }
    ICurrencyRepository Currencies { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}
public interface ILedgeRepository: IRepository<ILedgeRepository>
{
    Task<IEnumerable<ILedgeRepository>> GetEntriesByAccountIdAsync(string accountId);
    Task<IEnumerable<ILedgeRepository>> GetEntriesByDateRangeAsync(DateTime startDate, DateTime endDate);
}
