using Core.Application.Abstractions;
using Core.Application;
using Infrastructure.Data;

namespace Infrastructure;

/// <summary>
/// Unit of Work implementation for coordinating repositories
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly IStore _store;
    private readonly ApplicationDbContext _dbContext;
    private IAccountRepository? _accountRepository;
    private IAssetRepository? _assetRepository;
    private ILiabilityRepository? _liabilityRepository;
    private ICategoryRepository? _categoryRepository;
    private IBudgetRepository? _budgetRepository;
    private IUserRepository? _userRepository;
    private ILoanRepository? _loanRepository;
    private ILoanRepaymentRepository? _loanRepaymentRepository;
    private ICurrencyRepository? _currencyRepository;

    public UnitOfWork(IStore store, ApplicationDbContext dbContext)
    {
        _store = store;
        _dbContext = dbContext;
    }

    public IAccountRepository Accounts =>
        _accountRepository ??= new Repositories.AccountRepository(_dbContext);

    public IAssetRepository Assets =>
        _assetRepository ??= new Repositories.AssetRepository(_dbContext);

    public ILiabilityRepository Liabilities =>
        _liabilityRepository ??= new Repositories.LiabilityRepository(_dbContext);

    public ITransactionRepository Transactions =>
        _transactionRepository ??= new Repositories.TransactionRepository(_dbContext);

    public ICategoryRepository Categories =>
        _categoryRepository ??= new Repositories.CategoryRepository(_dbContext);

    public IBudgetRepository Budgets =>
        _budgetRepository ??= new Repositories.BudgetRepository(_dbContext);

    public IUserRepository Users =>
        _userRepository ??= new Repositories.UserRepository(_dbContext);

    public ILoanRepository Loans =>
        _loanRepository ??= new Repositories.LoanRepository(_dbContext);

    public ILoanRepaymentRepository LoanRepayments =>
        _loanRepaymentRepository ??= new Repositories.LoanRepaymentRepository(_dbContext);

    public ICurrencyRepository Currencies =>
        _currencyRepository ??= new Repositories.CurrencyRepository(_dbContext);

    private ITransactionRepository? _transactionRepository;

    public async Task<int> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }

    public Task BeginTransactionAsync()
    {
        return Task.CompletedTask;
    }

    public async Task CommitAsync()
    {
        await _dbContext.SaveChangesAsync();
    }

    public Task RollbackAsync()
    {
        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        await _dbContext.DisposeAsync();
    }
}

