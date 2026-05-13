using BosApi.DataLayer.Model;

namespace BosApi.DataLayer.Repositories
{
    public class EFAccountRepository : IAccountRepositoryImpl
    {
        private AccountDbContext db = new AccountDbContext();

        public AccountModel GetAccountFromRepository(int accountNo)
        {
            return db.Accounts.FirstOrDefault(a => a.AccountNo == accountNo);
        }

        public bool StoreIntoRepository(AccountModel account)
        {
            db.Accounts.Add(account);
            db.SaveChanges();
            return true;
        }

        public void UpdateActiveStatusInRepository(int accountNo, bool isActive, DateTime closedDate)
        {
            var accountToUpdate = db.Accounts.FirstOrDefault(a => a.AccountNo == accountNo);
            if (accountToUpdate != null)
            {
                accountToUpdate.IsActive = isActive;
                accountToUpdate.ClosedDate = closedDate;
            }
            db.SaveChanges();
        }

        public void UpdateBalanceInRepository(int accountNo, double amount)
        {
            var accountToUpdate = db.Accounts.FirstOrDefault(a => a.AccountNo == accountNo);
            if (accountToUpdate != null)
            {
                accountToUpdate.Balance  = amount;
            }
            db.SaveChanges();
        }
        public bool StoreIntoTransactionLog(TransferModel account)
        {
            db.TransactionsLog.Add(account);
            db.SaveChanges();
            return true;
        }
        public List<TransferModel> GetTransactionsFromLog(int accountNo)
         {
            DateTime today = DateTime.Today;  // Get today's date (without time part)

            var transactions = db.TransactionsLog
                .Where(transaction => transaction.TransferDate.Date == today && transaction.FromAccount == accountNo)
                .ToList();

            return transactions;

        }

    }
}
