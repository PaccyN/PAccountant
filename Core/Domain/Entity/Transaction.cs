using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domain;

public class Transaction
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    
    public TransactionKind Kind { get; set; }

    public string FromAccountId { get; set; } = string.Empty;

    public string ToAccountId { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Currency code is required")]
    [StringLength(10, ErrorMessage = "Currency code cannot exceed 10 characters")]
    public string CurrencyCode { get; set; } = "USD";

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public string CategoryId { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Note cannot exceed 500 characters")]
    public string Note { get; set; } = string.Empty;
}
