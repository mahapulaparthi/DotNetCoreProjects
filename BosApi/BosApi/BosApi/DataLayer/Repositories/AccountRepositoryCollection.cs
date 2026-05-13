using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BosApi.DataLayer.Model;

namespace BosApi.DataLayer.Repositories
{
    public class AccountRepositoryCollection : IAccountRepositoryImpl
    {
        public static List<AccountModel> Accounts { get; set; }
        public static List<TransferModel> TransferLog { get; set; }
        static AccountRepositoryCollection()
        {
            Accounts = new List<AccountModel>();
            TransferLog = new List<TransferModel>();
        }
        public bool StoreIntoRepository(AccountModel account)
        {
            bool isStored = false;
            if (!isStored)
            {
                Accounts.Add(account);
                isStored = true;
            }

            return isStored;
        }
        public AccountModel GetAccountFromRepository(int accountNo)
        {
            AccountModel account = null;
            foreach (var acc in Accounts)
            {
                if (acc.AccountNo == accountNo)
                {
                    account = acc;
                    break;
                }
            }
            return account;
        }
        public void UpdateBalanceInRepository(int accountNo, double amount)
        {
            foreach (var acc in Accounts)
            {
                if (acc.AccountNo == accountNo)
                {
                    acc.Balance = amount;
                    break;
                }
            }
        }
        public void UpdateActiveStatusInRepository(int accountNo, bool isActive, DateTime closedDate)
        {
            foreach (var acc in Accounts)
            {
                if (acc.AccountNo == accountNo)
                {
                    acc.IsActive = isActive;
                    acc.ClosedDate = closedDate;
                    break;
                }
            }
        }
        public bool StoreIntoTransactionLog(TransferModel account)
        {
            bool isStored = false;
            if (!isStored)
            {
                TransferLog.Add(account);
                isStored = true;
            }

            return isStored;
        }
        public List<TransferModel> GetTransactionsFromLog(int accountNo)
        {
            DateTime date = DateTime.Today;
            return (from transaction in TransferLog where transaction.TransferDate.Equals(date) & transaction.FromAccount.Equals(accountNo) select transaction).ToList();
        }
    }
}
