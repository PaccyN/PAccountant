using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Domain;

namespace Domain.Entities
{
    public class Loan
    {
        public string Id { get; init; } = Guid.NewGuid().ToString();

        public virtual Account Account { get; set; } = null!;

        [Required(ErrorMessage = "Account is required")]
        public string AccountId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Borrower name is required")]
        [StringLength(200, ErrorMessage = "Borrower name cannot exceed 200 characters")]
        public string Borrower { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 100, ErrorMessage = "Interest rate must be between 0 and 100")]
        public decimal InterestRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required(ErrorMessage = "Amount to pay is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount to pay must be greater than 0")]
        public decimal AmountToPay { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Amount paid cannot be negative")]
        public decimal AmountPaid { get; set; }

        public Currency Currency { get; set; } = new("USD", "USD", 1m);

        [Required(ErrorMessage = "Currency is required")]
        public string CurrencyId { get; set; } = "USD";

        [Required(ErrorMessage = "Loan date is required")]
        public DateTime LoanDate { get; set; }

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters")]
        public string Status { get; set; } = string.Empty;

        //audit fields
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedById { get; set; }
        public int UpdatedById { get; set; }
    }
}
