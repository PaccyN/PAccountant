using Core.Application.Abstractions;
using Core.Domain;
using Core.Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

/// <summary>
/// Database-backed repository for Account entities using Entity Framework Core
/// </summary>
public class AccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _context;

    public AccountRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetByIdAsync(string id)
    {
        return await _context.Accounts
            .Include(a => a.Currency)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Account>> GetAllAsync()
    {
        return await _context.Accounts
            .Include(a => a.Currency)
            .ToListAsync();
    }

    public async Task AddAsync(Account entity)
    {
        await _context.Accounts.AddAsync(entity);
    }

    public async Task UpdateAsync(Account entity)
    {
        _context.Accounts.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var account = await _context.Accounts.FindAsync(id);
        if (account != null)
        {
            _context.Accounts.Remove(account);
        }
    }

    public async Task<IEnumerable<Account>> GetAccountsByTypeAsync(string type)
    {
        // Placeholder for future typing system
        return await _context.Accounts
            .Include(a => a.Currency)
            .ToListAsync();
    }
}

/// <summary>
/// Database-backed repository for Asset entities using Entity Framework Core
/// </summary>
public class AssetRepository : IAssetRepository
{
    private readonly ApplicationDbContext _context;

    public AssetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Asset?> GetByIdAsync(string id)
    {
        return await _context.Assets
            .Include(a => a.Currency)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Asset>> GetAllAsync()
    {
        return await _context.Assets
            .Include(a => a.Currency)
            .ToListAsync();
    }

    public async Task AddAsync(Asset entity)
    {
        await _context.Assets.AddAsync(entity);
    }

    public async Task UpdateAsync(Asset entity)
    {
        _context.Assets.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var asset = await _context.Assets.FindAsync(id);
        if (asset != null)
        {
            _context.Assets.Remove(asset);
        }
    }

    public async Task<decimal> GetTotalAssetsAsync()
    {
        return await _context.Assets.SumAsync(a => a.Balance);
    }
}

/// <summary>
/// Database-backed repository for Liability entities using Entity Framework Core
/// </summary>
public class LiabilityRepository : ILiabilityRepository
{
    private readonly ApplicationDbContext _context;

    public LiabilityRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Liability?> GetByIdAsync(string id)
    {
        return await _context.Liabilities
            .Include(l => l.Currency)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<IEnumerable<Liability>> GetAllAsync()
    {
        return await _context.Liabilities
            .Include(l => l.Currency)
            .ToListAsync();
    }

    public async Task AddAsync(Liability entity)
    {
        await _context.Liabilities.AddAsync(entity);
    }

    public async Task UpdateAsync(Liability entity)
    {
        _context.Liabilities.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var liability = await _context.Liabilities.FindAsync(id);
        if (liability != null)
        {
            _context.Liabilities.Remove(liability);
        }
    }

    public async Task<decimal> GetTotalLiabilitiesAsync()
    {
        return await _context.Liabilities.SumAsync(l => l.Balance);
    }
}

/// <summary>
/// Database-backed repository for User entities using Entity Framework Core
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(string id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task AddAsync(User entity)
    {
        await _context.Users.AddAsync(entity);
    }

    public async Task UpdateAsync(User entity)
    {
        _context.Users.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
        }
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}

