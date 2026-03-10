using Application.DTO;
using Core.Application.Abstractions;
using Core.Domain;
using Domain.Entities;

namespace Core.Application.Services;

public interface ILoanService
{
    Task<IEnumerable<Loan>> GetAllLoansAsync();
    Task<Loan> GetLoanByIdAsync(string id);
    Task<Loan> CreateLoanAsync(LoanCreateDTO loanDto);
    Task<Loan> UpdateLoanAsync(LoanUpdateDTO loanDto);
    Task<Loan> RecordRepaymentAsync(string loanId, decimal amount);
    Task DeleteLoanAsync(string id);
}

public class LoanService : ILoanService
{
    private readonly IUnitOfWork _unitOfWork;

    public LoanService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Loan>> GetAllLoansAsync()
    {
        return await _unitOfWork.Loans.GetAllAsync();
    }

    public async Task<Loan> GetLoanByIdAsync(string id)
    {
        var loan = await _unitOfWork.Loans.GetByIdAsync(id);
        if (loan == null)
            throw new InvalidOperationException("Loan not found");
        return loan;
    }

    public async Task<Loan> CreateLoanAsync(LoanCreateDTO loanDto)
    {
        // Check if currency already exists in database, otherwise create new
        var currency = await _unitOfWork.Currencies.GetByCodeAsync(loanDto.CurrencyId);
        if (currency == null)
        {
            currency = new Currency(loanDto.CurrencyId, loanDto.CurrencyId);
            await _unitOfWork.Currencies.AddAsync(currency);
        }

        var loan = new Loan
        {
            AccountId = loanDto.AccountId,
            Borrower = loanDto.Borrower,
            Amount = loanDto.Amount,
            InterestRate = loanDto.InterestRate,
            AmountToPay = loanDto.AmountToPay,
            AmountPaid = 0, // Start with no payments
            Currency = currency,
            CurrencyId = loanDto.CurrencyId,
            LoanDate = loanDto.LoanDate ?? DateTime.UtcNow,
            Description = loanDto.Description,
            Status = loanDto.Status ?? "Active",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Loans.AddAsync(loan);
        await _unitOfWork.SaveChangesAsync();
        return loan;
    }

    public async Task<Loan> RecordRepaymentAsync(string loanId, decimal amount)
    {
        var loan = await _unitOfWork.Loans.GetByIdAsync(loanId);
        
        if (loan == null)
            throw new InvalidOperationException("Loan not found");

        // Update amount paid
        loan.AmountPaid += amount;
        loan.UpdatedAt = DateTime.UtcNow;

        // Check if fully paid
        if (loan.AmountPaid >= loan.AmountToPay)
        {
            loan.Status = "Paid";
            loan.AmountPaid = loan.AmountToPay; // Cap at amount to pay
        }

        await _unitOfWork.Loans.UpdateAsync(loan);
        await _unitOfWork.SaveChangesAsync();
        return loan;
    }

    public async Task<Loan> UpdateLoanAsync(LoanUpdateDTO loanDto)
    {
        var loan = await _unitOfWork.Loans.GetByIdAsync(loanDto.Id);
        
        if (loan == null)
            throw new InvalidOperationException("Loan not found");

        loan.AccountId = loanDto.AccountId;
        loan.Borrower = loanDto.Borrower;
        loan.Amount = loanDto.Amount;
        loan.InterestRate = loanDto.InterestRate;
        loan.AmountToPay = loanDto.AmountToPay;
        loan.CurrencyId = loanDto.CurrencyId;
        loan.LoanDate = loanDto.LoanDate ?? loan.LoanDate;
        loan.Description = loanDto.Description;
        loan.Status = loanDto.Status;
        loan.UpdatedAt = DateTime.UtcNow;
        
        await _unitOfWork.Loans.UpdateAsync(loan);
        await _unitOfWork.SaveChangesAsync();
        return loan;
    }

    public async Task DeleteLoanAsync(string id)
    {
        await _unitOfWork.Loans.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }
}

