namespace Application.DTO
{
    public class LoanCreateDTO
    {
        public string Id { get; set; } = string.Empty;
        public string AccountId { get; set; } = string.Empty;
        public string Borrower {get;set;} = string.Empty;
        public decimal Amount {get;set;}
        public decimal InterestRate {get;set;}
        public decimal AmountToPay {get;set;}
        public string CurrencyId {get;set;} = "USD";
        public DateTime? LoanDate {get;set;}
        public string Description {get;set;} = string.Empty;
        public string Status {get;set;} = string.Empty;
    }

    public class LoanUpdateDTO
    {
        public string Id { get; set; } = string.Empty;
        public string AccountId { get; set; } = string.Empty;
        public string Borrower {get;set;} = string.Empty;
        public decimal Amount {get;set;}
        public decimal InterestRate {get;set;}
        public decimal AmountToPay {get;set;}
        public string CurrencyId {get;set;} = "USD";
        public DateTime? LoanDate {get;set;}
        public string Description {get;set;} = string.Empty;
        public string Status {get;set;} = string.Empty;
    }

    public class LoanDeleteDTO
    {
        public string Id { get; set; } = string.Empty;
    }
}
