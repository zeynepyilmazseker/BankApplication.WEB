namespace BankApplication.WEB.Models
{
  
        public class BankAccount
        {
            public int AccountID { get; set; }
            public int CustomerID { get; set; }
            public string AccountNumber { get; set; } = string.Empty;
            public string IBAN { get; set; } = string.Empty;
            public decimal Balance { get; set; }
            public string AccountType { get; set; } = string.Empty;
            public DateTime CreatedDate { get; set; }
        }
   
}
