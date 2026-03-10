using BankingManagementsystem01.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace BankingManagementsystem01.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
        

         
        }

        // all  table           


        public DbSet<Account> Accounts { get; set; }

        public DbSet<Transaction> Transactions { get; set; }    
    }

   
}
