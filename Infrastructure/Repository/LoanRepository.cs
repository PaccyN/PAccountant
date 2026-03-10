using Core.Application.Abstractions;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly ApplicationDbContext _context;

    public LoanRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Loan?> GetByIdAsync(string id)
    {
        return await _context.Loans
            .Include(l => l.Account)
            .Include(l => l.Currency)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<IEnumerable<Loan>> GetAllAsync()
    {
        return await _context.Loans
            .Include(l => l.Account)
            .Include(l => l.Currency)
            .ToListAsync();
    }

    public async Task AddAsync(Loan entity)
    {
        await _context.Loans.AddAsync(entity);
    }

    public async Task UpdateAsync(Loan entity)
    {
        _context.Loans.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var loan = await _context.Loans.FindAsync(id);
        if (loan != null)
        {
            _context.Loans.Remove(loan);
        }
        await Task.CompletedTask;
    }

    public async Task<IEnumerable<Loan>> GetLoansByStatusAsync(string status)
    {
        return await _context.Loans
            .Include(l => l.Account)
            .Include(l => l.Currency)
            .Where(l => l.Status == status)
            .ToListAsync();
    }
}

