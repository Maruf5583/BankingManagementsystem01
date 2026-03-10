using BankingManagementsystem01.Data;
using BankingManagementsystem01.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BankingManagementsystem01.Controllers
{
    [Authorize ]
    public class TransactionController : Controller
    {
        private readonly AppDbContext _context;
        private  string UserId;

        public TransactionController (AppDbContext context)
        {
            _context = context;
          
        }

        public async Task<IActionResult> Index()
        {
            if (!this.User.IsInRole("Admin"))
            {
                int accoutId = await GetAccoutIdAsync();
                var transactions = await _context.Transactions.Include("Account").Where(x => x.AccountId == accoutId).ToListAsync();
                return View(transactions);
            }
            return View(await _context.Transactions.Include("Account").ToListAsync());

         
        }

        public async Task <IActionResult> Details( int id)
        {
            if (id<= 0) return BadRequest("Transaction id is required");
            var existingtransaction = await _context.Transactions.Include("Account").FirstOrDefaultAsync(x => x.Id == id);
            if (existingtransaction != null) {

                if (existingtransaction.Account != await GetAccoutAsync())

                    return BadRequest("Unauthorize Person");

                return View(existingtransaction);

            
            }
            return NotFound("transaction not found by Id ");
        }


        private async Task<Account> GetAccoutAsync()

        {

            var userAccout = await _context.Accounts.FirstOrDefaultAsync(x => x.UserId == AssinUserId());
            return userAccout;

        }

        private async Task <int> GetAccoutIdAsync ()
                    
        {

            var userAccout = await _context.Accounts.FirstOrDefaultAsync(x => x.UserId == AssinUserId());
            return userAccout.Id;

        }

        private string AssinUserId()
        {
            UserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return UserId;
        }
    }
}
