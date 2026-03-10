using System.Collections.Concurrent;
using Core.Domain;
using Core.Domain.Entities;
using Domain.Entities;

namespace Core.Application;

public interface IStore
{
    // Define only the members that LedgerService actually uses
    ConcurrentDictionary<string, Account> Accounts { get; }
    ConcurrentDictionary<string, Asset> Assets { get; }
    ConcurrentDictionary<string, Liability> Liabilities { get; }
    ConcurrentDictionary<string, Loan> Loans { get; }
    ConcurrentDictionary<string, Category> Categories { get; }
    ConcurrentDictionary<string, User> Users { get; }
    List<Transaction> Transactions { get; }
    List<Budget> Budgets { get; }
}
