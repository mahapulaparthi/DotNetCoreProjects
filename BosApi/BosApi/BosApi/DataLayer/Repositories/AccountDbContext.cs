using BosApi.DataLayer.Model;
using Microsoft.EntityFrameworkCore;

namespace BosApi.DataLayer.Repositories
{
    public class AccountDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-GUM6C9U\\SQLEXPRESS;Initial Catalog=BankDatabase;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        }
        public DbSet<AccountModel> Accounts { get; set; }
        public DbSet<TransferModel> TransactionsLog { get; set; }
    }
}
