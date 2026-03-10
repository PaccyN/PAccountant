using Core.Application.Abstractions;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class LoanRepaymentRepository : ILoanRepaymentRepository
{
    private readonly ApplicationDbContext _context;

    public LoanRepaymentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LoanRepayment?> GetByIdAsync(string id)
    {
        return await _context.LoanRepayments
            .Include(r => r.Loan)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<LoanRepayment>> GetAllAsync()
    {
        return await _context.LoanRepayments
            .Include(r => r.Loan)
            .ToListAsync();
    }

    public async Task AddAsync(LoanRepayment entity)
    {
        await _context.LoanRepayments.AddAsync(entity);
    }

    public async Task UpdateAsync(LoanRepayment entity)
    {
        _context.LoanRepayments.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(string id)
    {
        var repayment = await _context.LoanRepayments.FindAsync(id);
        if (repayment != null)
        {
            _context.LoanRepayments.Remove(repayment);
        }
        await Task.CompletedTask;
    }

    public async Task<IEnumerable<LoanRepayment>> GetRepaymentsByLoanIdAsync(string loanId)
    {
        return await _context.LoanRepayments
            .Include(r => r.Loan)
            .Where(r => r.LoanId == loanId)
            .ToListAsync();
    }
}

