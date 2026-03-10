using BankingManagementsystem01.Data;
using BankingManagementsystem01.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace BankingManagementsystem01.Helpers
{
    public static class Extentions
    {
        public static async Task<Account> GetUserAccountAsync(this string userId, AppDbContext _context)
        {
            var account = await _context.Accounts.FirstOrDefaultAsync(x => x.UserId == userId);
            if (account != null)

                return account;
             
            else  return null;



        }
    }
}
