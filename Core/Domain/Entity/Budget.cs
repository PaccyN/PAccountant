using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domain;

public class Budget
{
    public string Id { get; init; } = Guid.NewGuid().ToString();

    [Required(ErrorMessage = "Category is required")]
    public string CategoryId { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    [Required(ErrorMessage = "Monthly limit is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Monthly limit must be greater than 0")]
    public decimal MonthlyLimit { get; set; }
}
