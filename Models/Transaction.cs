namespace BankingManagementsystem01.Models
{
    public class Transaction
    {

        public int Id { get; set; }

        public int AccountId { get; set; }

        public TransactionType TransactionType { get; set; }

        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        // Navigation property

       public Account Account { get; set; }



    }

    public enum TransactionType { 
    
    withdraw ,
    deposite
    
    }
}
