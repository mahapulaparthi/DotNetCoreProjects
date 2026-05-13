using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Entities.Transactions;
using BosApi.DataLayer.Model;
using System.ComponentModel.DataAnnotations;

namespace BosApi.BusinessLayer.Business.Mappers
{
    public class AccountMapper
    {
        public AccountModel MapAccountToRepoModel(Account account)
        {
            AccountModel accountModel = new AccountModel();
            accountModel.AccountNo = account.AccountNo;
            accountModel.Name = account.Name;
            accountModel.PinNumber = account.PinNumber;
            accountModel.Balance = account.Balance;
            accountModel.IsActive = account.IsActive;
            accountModel.ActivatedDate = account.ActivatedDate;
            accountModel.ClosedDate = account.ClosedDate;
            accountModel.Privilege = (DataLayer.Model.Privilege)account.Privilege;

            return accountModel;
        }
        public Account MapAccountToBusinessEntity(AccountModel accountModel)
        {
            Account account = new Account();
            account.AccountNo = accountModel.AccountNo;
            account.Name = accountModel.Name;
            account.PinNumber = accountModel.PinNumber;
            account.Balance = accountModel.Balance;
            account.IsActive = accountModel.IsActive;
            account.ActivatedDate = accountModel.ActivatedDate;
            account.ClosedDate = accountModel.ClosedDate;
            account.Privilege = (Entities.Accounts.Privilege)accountModel.Privilege;

            return account;
        }
        public TransferModel MapAccountToTransferModel(Transfer transfer)
        {
            TransferModel transferModel = new TransferModel();
            transferModel.FromAccount = transfer.FromAccount;
            transferModel.ToAccount = transfer.ToAccount;
            transferModel.Amount = transfer.Amount;
            transferModel.TransferMode = transfer.TransferMode;
            transferModel.TransferDate = DateTime.Now;

            return transferModel;
        }
        public List<Transfer> MapTransactionsToBusinessEntity(List<TransferModel> transactions)
        {
            List<Transfer> transactionsList = new List<Transfer>();
            foreach (TransferModel trans in transactions)
            {
                Transfer transfer = new Transfer();
                transfer.FromAccount = trans.FromAccount;
                transfer.ToAccount = trans.ToAccount;
                transfer.Amount = trans.Amount;
                transfer.TransferMode = trans.TransferMode;
                transfer.TransactionDate = trans.TransferDate;
                transactionsList.Add(transfer);
            }
            return transactionsList;

        }
    }
}
