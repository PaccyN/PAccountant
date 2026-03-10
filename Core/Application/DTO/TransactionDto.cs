using Core.Domain;

namespace Core.Application.DTO;

/// <summary>
/// Data Transfer Object for Transaction requests
/// </summary>
public class CreateTransactionRequest
{
    public TransactionKind Kind { get; set; }
    public string FromAccountId { get; set; } = string.Empty;
    public string ToAccountId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string CategoryId { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}

/// <summary>
/// Data Transfer Object for Transaction responses
/// </summary>
public class TransactionDto
{
    public string Id { get; set; } = string.Empty;
    public TransactionKind Kind { get; set; }
    public string FromAccountId { get; set; } = string.Empty;
    public string ToAccountId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public DateTime Date { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}
