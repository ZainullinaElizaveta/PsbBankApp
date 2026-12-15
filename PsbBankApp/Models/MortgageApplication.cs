using System;

namespace PsbBankApp.Models
{
    public class MortgageApplication
    {
        public int Id { get; set; }
        public string ClientFullName { get; set; }
        public decimal LoanAmount { get; set; }
        public int TermMonths { get; set; }
        public decimal InterestRate { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
