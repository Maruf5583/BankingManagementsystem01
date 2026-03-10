using BankingManagementsystem01.Data;
using BankingManagementsystem01.Helpers;
using BankingManagementsystem01.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;


namespace BankingManagementsystem01.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        private readonly UserManager<IdentityUser> _userManager;


        // constructor injection

        public AccountController(AppDbContext context , UserManager <IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Account
        [Authorize(Roles = "Admin ")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Accounts.ToListAsync());
        }

        // GET: Account/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts.Include(x => x.Transactions)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }


        [Authorize(Roles = "Customer")]
        [Route("/Account/View/{accountNumber}")]
        public async Task<IActionResult> AccountView( string accountNumber)
        {
            if (accountNumber == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts.Include(x => x.Transactions)
                .FirstOrDefaultAsync(m => m.AccountNumber == accountNumber);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        // GET: Account/Create
        public async Task<IActionResult> Create()
        {

            await BuildUserSelectListAsync();
            return View();
            
        }

        // POST: Account/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin ")]
        public async Task<IActionResult> Create([Bind("Id ,AccountNumber,Balance,UserId, AccountName,Status")]Account account)
        {
            if (ModelState.IsValid)
            {
                // var existingAccount = await _context.Accounts.FirstOrDefaultAsync(x => x.AccountNumber==account.AccountNumber);
                var existingAccount = await _context.Accounts.Where(X => X.AccountNumber == account.AccountNumber || X.UserId == account.UserId).FirstOrDefaultAsync();

                if (existingAccount != null)
                {
                    ModelState.AddModelError("", $"Account is already exist!");
                    return View(account);
                }
                // account.UserId = LoggedInUserId; // 🔐 security
                _context.Add(account);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await BuildUserSelectListAsync();
            return View(account);
        }


        // GET: Account/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            await BuildUserSelectListAsync();
            return View(account);
        }

        // POST: Account/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AccountNumber,Balance,UserId,AccountName,Status")] Account account)
        {
            if (id != account.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(account);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccountExists(account.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            await BuildUserSelectListAsync();
            return View(account);
        }

        // GET: Account/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account != null)
            {
                _context.Accounts.Remove(account);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Deposite()
        {
            //  var accounts = await _context.Accounts.ToListAsync();
            //  ViewData["Accounts"] = new SelectList(accounts, "AccountNumber", "AccountNumber");

            await BuildAccountSelectListAsync();
           

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin ,Customer")]

        public async Task<IActionResult> Deposite( decimal amount , string accountNumber)
        {
            if (amount < 500)
            {
                ModelState.AddModelError("", "Deposite ammount must be 500");
                return View();
            }

            var account = new Account();

            if (User.IsInRole("Admin") && !string.IsNullOrEmpty(accountNumber))
            {
                account = await _context.Accounts
                    .FirstOrDefaultAsync(x => x.AccountNumber == accountNumber);
            }
            else
            {
                string userId = this.HttpContext.User
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                account = userId.GetUserAccountAsync(_context).Result;
            }

            if (account != null) {

                account.Balance=account.Balance +amount;
                _context.Accounts.Update(account);
                await _context.SaveChangesAsync();

                var Transaction = new Transaction
                {
                    AccountId = account.Id,
                    Amount = amount,
                    TransactionType = TransactionType.deposite,
                    TransactionDate = DateTime.UtcNow
                };

                await _context.Transactions.AddAsync(Transaction);
                await _context.SaveChangesAsync();

                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return RedirectToAction("AccountView",
                   new { accountNumber = account.AccountNumber });
                }

            }

            ModelState.AddModelError("", "Select your account");
            await BuildAccountSelectListAsync();
            return View();


        }


        [HttpGet]
        public async Task<IActionResult> withdraw()
        {

           await BuildAccountSelectListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin ,Customer")]

        public async Task<IActionResult> Withdraw( decimal amount , string accountNumber)
        {
            var account = new Account();

            if (User.IsInRole("Admin") && !string.IsNullOrEmpty(accountNumber))
            {
                account = await _context.Accounts
                    .FirstOrDefaultAsync(x => x.AccountNumber == accountNumber);
            }
            else
            {
                string userId = this.HttpContext.User
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                account = userId.GetUserAccountAsync(_context).Result;
            }

            if (account != null)
            {

                if (account.Balance - amount < 0)
                {
                    ModelState.AddModelError("", $"withdraw amount less then {account.Balance}");
                    return View();
                }
                account.Balance = account.Balance - amount;
                _context.Accounts.Update(account);
                await _context.SaveChangesAsync();

                var Transaction = new Transaction
                {
                    AccountId = account.Id,
                    Amount = amount,
                    TransactionType = TransactionType.withdraw,
                    TransactionDate = DateTime.UtcNow
                };

                await _context.Transactions.AddAsync(Transaction);
                await _context.SaveChangesAsync();

                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return RedirectToAction("AccountView",
                   new { accountNumber = account.AccountNumber });
                }

            }
            await BuildAccountSelectListAsync();

            ModelState.AddModelError("", "Please select the account");

            return View();


        }





        // private methosd
        private bool AccountExists(int id)
        {
            return _context.Accounts.Any(e => e.Id == id);
        }

        private string LoggedInUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);





        private async Task BuildSelectListAsync()
        {
            var accounts = await _context.Accounts.ToListAsync();
            var users = await _userManager.Users.ToListAsync();
            ViewBag.Users = new SelectList(users, "Id", "Email");


            ViewBag.Accounts = new SelectList(accounts, "AccountNumber", "AccountNumber");
        }

        private async Task BuildAccountSelectListAsync()
        {
            var accounts = await _context.Accounts.ToListAsync();


            ViewBag.Accounts = new SelectList(accounts, "AccountNumber", "AccountNumber");
        }

        private async Task BuildUserSelectListAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            ViewBag.Users = new SelectList(users, "Id", "Email");
        }
    }


}
