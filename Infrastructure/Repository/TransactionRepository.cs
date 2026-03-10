using Core.Application.Abstractions;
using Core.Domain;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

/// <summary>
/// Database-backed repository for Transaction entities using Entity Framework Core
/// </summary>
public class TransactionRepository : ITransactionRepository
{
    private readonly ApplicationDbContext _context;

    public TransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Transaction?> GetByIdAsync(string id)
    {
        return await _context.Transactions.FindAsync(id);
    }

    public async Task<IEnumerable<Transaction>> GetAllAsync()
    {
        return await _context.Transactions.ToListAsync();
    }

    public async Task AddAsync(Transaction entity)
    {
        await _context.Transactions.AddAsync(entity);
    }

    public async Task UpdateAsync(Transaction entity)
    {
        _context.Transactions.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
        }
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Transactions
            .Where(t => t.Date >= startDate && t.Date <= endDate)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByCategoryAsync(string categoryId)
    {
        return await _context.Transactions
            .Where(t => t.CategoryId == categoryId)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByAccountAsync(string accountId)
    {
        return await _context.Transactions
            .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }
}

/// <summary>
/// Database-backed repository for Category entities using Entity Framework Core
/// </summary>
public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Category?> GetByIdAsync(string id)
    {
        return await _context.Categories.FindAsync(id);
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task AddAsync(Category entity)
    {
        await _context.Categories.AddAsync(entity);
    }

    public async Task UpdateAsync(Category entity)
    {
        _context.Categories.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
        }
    }

    public async Task<Category?> GetByNameAsync(string name)
    {
        return await _context.Categories.FirstOrDefaultAsync(c => c.Name == name);
    }
}

/// <summary>
/// Database-backed repository for Budget entities using Entity Framework Core
/// </summary>
public class BudgetRepository : IBudgetRepository
{
    private readonly ApplicationDbContext _context;

    public BudgetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Budget?> GetByIdAsync(string id)
    {
        return await _context.Budgets.FindAsync(id);
    }

    public async Task<IEnumerable<Budget>> GetAllAsync()
    {
        return await _context.Budgets.ToListAsync();
    }

    public async Task AddAsync(Budget entity)
    {
        await _context.Budgets.AddAsync(entity);
    }

    public async Task UpdateAsync(Budget entity)
    {
        _context.Budgets.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var budget = await _context.Budgets.FindAsync(id);
        if (budget != null)
        {
            _context.Budgets.Remove(budget);
        }
    }

    public async Task<Budget?> GetBudgetByCategoryAsync(string categoryId)
    {
        return await _context.Budgets.FirstOrDefaultAsync(b => b.CategoryId == categoryId);
    }
}

/// <summary>
/// Database-backed repository for Currency entities using Entity Framework Core
/// </summary>
public class CurrencyRepository : ICurrencyRepository
{
    private readonly ApplicationDbContext _context;

    public CurrencyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Currency?> GetByIdAsync(string id)
    {
        return await _context.Currencies.FindAsync(id);
    }

    public async Task<IEnumerable<Currency>> GetAllAsync()
    {
        return await _context.Currencies.ToListAsync();
    }

    public async Task AddAsync(Currency entity)
    {
        await _context.Currencies.AddAsync(entity);
    }

    public async Task UpdateAsync(Currency entity)
    {
        _context.Currencies.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var currency = await _context.Currencies.FindAsync(id);
        if (currency != null)
        {
            _context.Currencies.Remove(currency);
        }
    }

    public async Task<Currency?> GetByCodeAsync(string code)
    {
        return await _context.Currencies.FirstOrDefaultAsync(c => c.Code == code);
    }
}

