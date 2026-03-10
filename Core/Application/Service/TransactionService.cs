using Core.Application.Abstractions;
using Core.Application.DTO;
using Core.Domain;

namespace Core.Application.Services;

/// <summary>
/// Service for managing financial transactions
/// </summary>
public interface ITransactionService
{
    Task<(bool Success, string? Error)> AddTransactionAsync(Domain.Transaction transaction);
    Task<TransactionDto?> GetTransactionAsync(string id);
    Task<IEnumerable<TransactionDto>> GetRecentTransactionsAsync(int count = 20);
    Task<IEnumerable<TransactionDto>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<TransactionDto>> GetTransactionsByCategoryAsync(string categoryId);
}

/// <summary>
/// Transaction service implementation
/// </summary>
public class TransactionService : ITransactionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAccountRepository _accountRepository;
    private readonly IAssetRepository _assetRepository;
    private readonly ILiabilityRepository _liabilityRepository;

    public event EventHandler? OnTransactionAdded;
    public event EventHandler<string>? OnError;

    public TransactionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _accountRepository = unitOfWork.Accounts;
        _assetRepository = unitOfWork.Assets;
        _liabilityRepository = unitOfWork.Liabilities;
    }

    public async Task<(bool Success, string? Error)> AddTransactionAsync(Domain.Transaction transaction)
    {
        // Validate transaction
        var validationError = ValidateTransaction(transaction);
        if (validationError != null)
        {
            OnError?.Invoke(this, validationError);
            return (false, validationError);
        }

        // Add transaction
        await _unitOfWork.Transactions.AddAsync(transaction);
        
        // Update account balances
        await ApplyTransactionAsync(transaction);
        
        // Save changes
        await _unitOfWork.SaveChangesAsync();

        OnTransactionAdded?.Invoke(this, EventArgs.Empty);
        return (true, null);
    }

    public async Task<TransactionDto?> GetTransactionAsync(string id)
    {
        var transaction = await _unitOfWork.Transactions.GetByIdAsync(id);
        return transaction == null ? null : MapToDto(transaction);
    }

    public async Task<IEnumerable<TransactionDto>> GetRecentTransactionsAsync(int count = 20)
    {
        var transactions = await _unitOfWork.Transactions.GetAllAsync();
        return transactions
            .OrderByDescending(t => t.Date)
            .Take(count)
            .Select(MapToDto);
    }

    public async Task<IEnumerable<TransactionDto>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var transactions = await _unitOfWork.Transactions.GetTransactionsByDateRangeAsync(startDate, endDate);
        return transactions.Select(MapToDto);
    }

    public async Task<IEnumerable<TransactionDto>> GetTransactionsByCategoryAsync(string categoryId)
    {
        var transactions = await _unitOfWork.Transactions.GetTransactionsByCategoryAsync(categoryId);
        return transactions.Select(MapToDto);
    }

    private string? ValidateTransaction(Domain.Transaction transaction)
    {
        // Validate required fields
        if (transaction.Amount <= 0)
            return "Amount must be greater than zero.";

        if (transaction.Kind == TransactionKind.LoanGiven && string.IsNullOrEmpty(transaction.FromAccountId))
            return "LoanGiven must withdraw cash from an account.";

        if ((transaction.Kind == TransactionKind.DebtRepayment || transaction.Kind == TransactionKind.LoanRepayment) 
            && string.IsNullOrEmpty(transaction.FromAccountId))
            return "Repayments must withdraw cash from an account.";

        return null;
    }

    private async Task ApplyTransactionAsync(Domain.Transaction transaction)
    {
        // Update source account
        if (!string.IsNullOrEmpty(transaction.FromAccountId))
        {
            var fromAccount = await _accountRepository.GetByIdAsync(transaction.FromAccountId);
            if (fromAccount != null)
            {
                fromAccount.Balance -= transaction.Amount;
                await _accountRepository.UpdateAsync(fromAccount);
            }
        }

        // Update destination account
        if (!string.IsNullOrEmpty(transaction.ToAccountId))
        {
            var toAccount = await _accountRepository.GetByIdAsync(transaction.ToAccountId);
            if (toAccount != null)
            {
                toAccount.Balance += transaction.Amount;
                await _accountRepository.UpdateAsync(toAccount);
            }
        }

        // Handle special transaction kinds
        switch (transaction.Kind)
        {
            case TransactionKind.LoanGiven:
                var loan = new Asset { Name = $"Loan to {transaction.Note}", Balance = transaction.Amount };
                await _assetRepository.AddAsync(loan);
                break;

            case TransactionKind.LoanRepayment:
                var loanAsset = (await _assetRepository.GetAllAsync())
                    .FirstOrDefault(a => a.Name.Contains(transaction.Note));
                if (loanAsset != null)
                {
                    loanAsset.Balance -= transaction.Amount;
                    await _assetRepository.UpdateAsync(loanAsset);
                }
                break;

            case TransactionKind.DebtRepayment:
                var liability = (await _liabilityRepository.GetAllAsync())
                    .FirstOrDefault(l => transaction.Note.Contains(l.Name));
                if (liability != null)
                {
                    liability.Balance -= transaction.Amount;
                    await _liabilityRepository.UpdateAsync(liability);
                }
                break;
        }
    }

    private TransactionDto MapToDto(Domain.Transaction transaction)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            Kind = transaction.Kind,
            FromAccountId = transaction.FromAccountId,
            ToAccountId = transaction.ToAccountId,
            Amount = transaction.Amount,
            CurrencyCode = transaction.CurrencyCode,
            Date = transaction.Date,
            CategoryId = transaction.CategoryId,
            Note = transaction.Note
        };
    }
}
