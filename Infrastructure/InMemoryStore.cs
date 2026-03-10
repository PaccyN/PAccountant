using System.Collections.Concurrent;
using Core.Application;
using Core.Domain;
using Core.Domain.Entities;
using Domain.Entities;

namespace Infrastructure;

public class InMemoryStore:IStore
{
    public ConcurrentDictionary<string, Account> Accounts { get; } = new();
    public ConcurrentDictionary<string, Asset> Assets { get; } = new();
    public ConcurrentDictionary<string, Liability> Liabilities { get; } = new();
    public ConcurrentDictionary<string, Loan> Loans { get; } = new();
    public ConcurrentDictionary<string, Category> Categories { get; } = new();
    public ConcurrentDictionary<string, User> Users { get; } = new();
    public List<Transaction> Transactions { get; } = new();
    public List<Budget> Budgets { get; } = new();

    public InMemoryStore()
    {
        // // Seed a default account and categories
        // var acc = new Account { Name = "Checking", Balance = 1000m };
        // Accounts[acc.Id] = acc;

        // Seed default categories
        var categories = new[]
        {
            new Category("c1", "General"),
            new Category("c2", "Food & Dining"),
            new Category("c3", "Transportation"),
            new Category("c4", "Shopping"),
            new Category("c5", "Entertainment"),
            new Category("c6", "Bills & Utilities"),
            new Category("c7", "Health"),
            new Category("c8", "Travel"),
            new Category("c9", "Income"),
            new Category("c10", "Transfer")
        };

        foreach (var cat in categories)
        {
            Categories[cat.Id] = cat;
        }
    }
}
