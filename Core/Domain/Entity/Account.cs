using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domain;

public class Account
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    
    [Required(ErrorMessage = "Account number is required")]
    [StringLength(50, ErrorMessage = "Account number cannot exceed 50 characters")]
    public string AccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Account name is required")]
    [StringLength(100, ErrorMessage = "Account name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    public Currency Currency { get; set; } = new("RWF", "RWF", 1m);

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "Balance cannot be negative")]
    public decimal Balance { get; set; } = 0m;

    public List<Transaction> Transactions { get; } = new();
}
