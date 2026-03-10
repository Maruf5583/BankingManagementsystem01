using System.Diagnostics;
using System.Security.Claims;
using BankingManagementsystem01.Data;
using BankingManagementsystem01.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingManagementsystem01.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        [Route("/dashboard/admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            var accounts = await _context.Accounts.ToListAsync();
            var transactions = await _context.Transactions.Include("Account").ToListAsync();

            var vm = new AdminDashboardViewModel
            {
                TotalAccounts = accounts.Count,
                TotalTransactions = transactions.Count,
                TotalAmount = accounts.Sum(a => a.Balance),
                TotalDeposits = transactions
                    .Where(t => t.TransactionType == TransactionType.deposite)
                    .Sum(t => t.Amount),
                TotalWithdrawals = transactions
                    .Where(t => t.TransactionType == TransactionType.withdraw)
                    .Sum(t => t.Amount),
                RecentAccounts = accounts
                    .OrderByDescending(a => a.Id)
                    .Take(5)
                    .ToList(),
                RecentTransactions = transactions
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(5)
                    .ToList()
            };

            return View(vm);
        }

        [Authorize(Roles = "Customer")]
        [Route("/dashboard/customer")]
        public async Task<IActionResult> CustomerDashboard()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.UserId == userId);

            if (account == null)
                return RedirectToAction("Index");

            var transactions = await _context.Transactions
                .Where(t => t.AccountId == account.Id)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            var vm = new CustomerDashboardViewModel
            {
                Account = account,
                TotalTransactions = transactions.Count,
                TotalDeposits = transactions
                    .Where(t => t.TransactionType == TransactionType.deposite)
                    .Sum(t => t.Amount),
                TotalWithdrawals = transactions
                    .Where(t => t.TransactionType == TransactionType.withdraw)
                    .Sum(t => t.Amount),
                RecentTransactions = transactions.Take(5).ToList()
            };

            return View(vm);
        }

        [Authorize]
        [Route("/dashbord")]
        public IActionResult Dashbord()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("AdminDashboard");
            else
                return RedirectToAction("CustomerDashboard");
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}