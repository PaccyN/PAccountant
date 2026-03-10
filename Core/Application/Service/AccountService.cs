using Core.Application.Abstractions;
using Core.Application.DTO;
using Core.Application.DTOs;
using Core.Domain;

namespace Core.Application.Services;

/// <summary>
/// Service for managing accounts
/// </summary>
public interface IAccountService
{
    Task<AccountDto> CreateAccountAsync(CreateAccountRequest request);
    Task<AccountDto?> GetAccountAsync(string id);
    Task<IEnumerable<AccountDto>> GetAllAccountsAsync();
    Task<AccountDetailDto?> GetAccountDetailsAsync(string id);
    Task UpdateAccountAsync(string id, CreateAccountRequest request);
    Task DeleteAccountAsync(string id);
}

/// <summary>
/// Account service implementation
/// </summary>
public class AccountService : IAccountService
{
    private readonly IUnitOfWork _unitOfWork;

    public AccountService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AccountDto> CreateAccountAsync(CreateAccountRequest request)
    {
        // Generate account number if not provided
        var accountNumber = request.AccountNumber;
        if (string.IsNullOrWhiteSpace(accountNumber))
        {
            accountNumber = GenerateAccountNumber();
        }

        // Check if currency already exists in database, otherwise create new
        var currency = await _unitOfWork.Currencies.GetByCodeAsync(request.CurrencyCode);
        if (currency == null)
        {
            currency = new Currency(request.CurrencyCode, request.CurrencyCode);
            await _unitOfWork.Currencies.AddAsync(currency);
        }

        var account = new Account
        {
            Name = request.Name,
            AccountNumber = accountNumber,
            Currency = currency,
            Balance = request.InitialBalance
        };

        await _unitOfWork.Accounts.AddAsync(account);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(account);
    }

    public async Task<AccountDto?> GetAccountAsync(string id)
    {
        var account = await _unitOfWork.Accounts.GetByIdAsync(id);
        return account == null ? null : MapToDto(account);
    }

    public async Task<IEnumerable<AccountDto>> GetAllAccountsAsync()
    {
        var accounts = await _unitOfWork.Accounts.GetAllAsync();
        return accounts.Select(MapToDto);
    }

    public async Task<AccountDetailDto?> GetAccountDetailsAsync(string id)
    {
        var account = await _unitOfWork.Accounts.GetByIdAsync(id);
        if (account == null)
            return null;

        var transactions = await _unitOfWork.Transactions.GetTransactionsByAccountAsync(id);

        return new AccountDetailDto
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            Name = account.Name,
            CurrencyCode = account.Currency.Code,
            Balance = account.Balance,
            Transactions = transactions.Select(t => MapTransactionToDto(t)).ToList()
        };
    }

    public async Task UpdateAccountAsync(string id, CreateAccountRequest request)
    {
        var account = await _unitOfWork.Accounts.GetByIdAsync(id);
        if (account == null)
            throw new InvalidOperationException("Account {id} not found.");

        // Check if currency already exists in database, otherwise create new
        var currency = await _unitOfWork.Currencies.GetByCodeAsync(request.CurrencyCode);
        if (currency == null)
        {
            currency = new Currency(request.CurrencyCode, request.CurrencyCode);
            await _unitOfWork.Currencies.AddAsync(currency);
        }

        account.Name = request.Name;
        account.Currency = currency;

        await _unitOfWork.Accounts.UpdateAsync(account);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAccountAsync(string id)
    {
        await _unitOfWork.Accounts.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }

    private AccountDto MapToDto(Account account)
    {
        return new AccountDto
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            Name = account.Name,
            CurrencyCode = account.Currency.Code,
            Balance = account.Balance
        };
    }

    private string GenerateAccountNumber()
    {
        // Generate a unique account number (format: ACC + random 8 digits)
        var random = new Random();
        return $"ACC{random.Next(10000000, 99999999)}";
    }

    private TransactionDto MapTransactionToDto(Transaction transaction)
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

