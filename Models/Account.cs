using BankingManagementsystem01.constants;
using System.ComponentModel.DataAnnotations;

namespace BankingManagementsystem01.Models
{
    public class Account
    {

        public int Id { get; set; }

        [StringLength(100)]
        public string AccountNumber { get; set; }

        public decimal Balance { get; set; }

        public string UserId { get; set; }

        // New fied add



        [StringLength(50)]
        public string AccountName { get; set; }

        public AccountStatus Status { get; set; }

        // Navigation property

        public IEnumerable <Transaction> Transactions { get; set; }
    }
}
