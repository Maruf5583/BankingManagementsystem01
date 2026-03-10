using BankingManagementsystem01.Models;

namespace BankingManagementsystem01.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalAccounts { get; set; }
        public int TotalTransactions { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
        public List<Account> RecentAccounts { get; set; } = new();
        public List<Transaction> RecentTransactions { get; set; } = new();
    }

    public class CustomerDashboardViewModel
    {
        public Account? Account { get; set; }
        public int TotalTransactions { get; set; }
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
        public List<Transaction> RecentTransactions { get; set; } = new();
    }
}