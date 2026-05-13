using BosApi.DataLayer.Model;

namespace BosApi.DataLayer.Repositories
{
    public interface IAccountRepositoryImpl
    {
        public bool StoreIntoRepository(AccountModel account);
        public AccountModel GetAccountFromRepository(int accountNo);
        public void UpdateBalanceInRepository(int accountNo, double amount);
        public void UpdateActiveStatusInRepository(int accountNo, bool isActive, DateTime closedDate);
        public List<TransferModel> GetTransactionsFromLog(int accountNo);
        public bool StoreIntoTransactionLog(TransferModel account);
    }
}
