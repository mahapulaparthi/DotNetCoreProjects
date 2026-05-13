using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Entities.Transactions;
using BosApi.BusinessLayer.Business.Exceptions;
using BosApi.BusinessLayer.Business.Mappers;
using BosApi.DataLayer.Model;
using BosApi.DataLayer.Repositories;

namespace BosApi.BusinessLayer.Business.Manager
{
    public class AccountManager
    {
        internal IAccountImpl AccountImpl;
        internal IAccountRepositoryImpl AccountRepoImpl;
        internal AccountMapper AccountMapper;
        public AccountManager()
        {
            AccountRepoImpl = AccountRepositoryFactory.Create();
            AccountMapper = new AccountMapper();
        }
        public void CreateIAccountImpl(string accountType)
        {
            try
            {
                AccountImpl = AccountImplFactory.Create(accountType);
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        /// <summary>
        /// Opens an account if it is not already active, and activates it after opening.
        /// </summary>
        /// <param name="account">The account to be opened.</param>
        /// <returns>
        /// Returns <c>true</c> if the account was successfully opened and activated; otherwise, returns <c>false</c>.
        /// </returns>
        /// <exception cref="AlreadyActiveException">
        /// Thrown when the account is already active.
        /// </exception>
        public bool Open(Account account)
        {
            bool isOpened = false;  // Variable to track if the account is successfully opened and activated.

            if (account == null)
            {
                throw new AccountNullException("Account Cannot be Null");
            }
            // Check if the account is already active. If it is, throw an exception.
            if (IsAccountActive(account))
            {
                throw new AlreadyActiveException("Account already Exists");
            }
            
            try
            {
                // Attempt to open the account by calling the implementation method.
                isOpened = AccountImpl.OpenAccount(account);

                Account _account = null;
                AccountModel accountToStore = null;

                // If account was successfully opened, try to activate it.
                _account = ActivateAccount(isOpened, account);
                accountToStore= AccountMapper.MapAccountToRepoModel(_account);
                isOpened = AccountRepoImpl.StoreIntoRepository(accountToStore);

            }
            catch (AlreadyActiveException ex)
            {
                // Catch the exception if the account is already active.
                // Log the exception message to the console.
                Console.WriteLine(ex.Message);

                // Ensure isOpened is set to false since the account couldn't be opened.
                isOpened = false;
            }
            // Return the result: true if the account was successfully opened and activated, otherwise false.
            return isOpened;
        }
        protected bool IsAccountActive(Account account)
        {
            return account.IsActive;
        }
        protected Account ActivateAccount(bool status, Account account)
        {
            bool isActivated = false;
            if (status)
            {
                Random random = new Random();
                int accountNo = random.Next(1000, int.MaxValue);
                account.AccountNo = accountNo;
                account.IsActive = status;
                account.ActivatedDate = DateTime.Now;
                account.Balance = 0;
                isActivated = true;
            }
            return account;
        }
        /// <summary>
        /// Withdraws a specified amount from an account if the account is active, 
        /// the pin is valid, and sufficient funds are available.
        /// </summary>
        /// <param name="accountNumber">The account number from which the withdrawal is to be made.</param>
        /// <param name="amount">The amount to withdraw from the account.</param>
        /// <param name="pinNumber">The PIN number used to authenticate the transaction.</param>
        /// <returns>
        /// Returns <c>true</c> if the withdrawal was successful; otherwise, returns <c>false</c>.
        /// </returns>
        /// <exception cref="AccountAlreadyClosedException">
        /// Thrown when the account is not active (closed).
        /// </exception>
        /// <exception cref="AccountNotExistException">
        /// Thrown when the account does not exist.
        /// </exception>
        public bool Withdraw(int accountNumber, double amount, string pinNumber)
        {
            bool IsWithdrawn = false;  // Flag to track if the withdrawal was successful.

            // Retrieve the account from the repository using the provided account number.
            AccountModel getAccount = AccountRepoImpl.GetAccountFromRepository(accountNumber);

            Account account = null;
            account = AccountMapper.MapAccountToBusinessEntity(getAccount);

            // If the account exists in the repository, proceed with the withdrawal process.
            if (account != null)
            {
                // Check if the account is active; if not, throw an exception.
                if (!IsAccountActive(account))
                {
                    throw new AccountAlreadyClosedException("Account not Active");
                }

                // Verify if the provided PIN number is correct for the account.
                if (CheckIfPinNumberIsValid(pinNumber, account))
                {
                    // Check if the account has enough funds for the withdrawal.
                    if (CheckFundsAvailability(amount, account))
                    {
                        // Attempt to withdraw the specified amount from the account.
                        if (WithdrawAmount(amount, account))
                        {
                            AccountRepoImpl.UpdateBalanceInRepository(accountNumber, account.Balance);
                            // If the withdrawal was successful, set IsWithdrawn to true.
                            IsWithdrawn = true;
                        }
                    }
                }
            }
            else
            {
                // If the account does not exist in the repository, throw an exception.
                throw new AccountNotExistException("Account doesn't exist");
            }

            // Return whether the withdrawal was successful or not.
            return IsWithdrawn;
        }
        protected bool CheckIfPinNumberIsValid(string pinnumber, Account account)
        {
            bool isValid = false;
            if (account.PinNumber != pinnumber)
                throw new PinNumberInvalidException("Pin number is not valid");
            else
                isValid = true;
            return isValid;
        }
        protected bool CheckFundsAvailability(double amount, Account account)
        {
            bool isAvailable = false;
            if (account.Balance < amount)
                throw new InSufficientFundException("Insufficient funds");
            else
                isAvailable = true;

            return isAvailable;
        }
        protected bool WithdrawAmount(double amount, Account account)
        {
            bool isWithdrawn = false;
            account.Balance -= amount;
            isWithdrawn = true;

            return isWithdrawn;
        }
        /// <summary>
        /// Deposits a specified amount into an account if the account is active.
        /// </summary>
        /// <param name="accountNo">The account number to which the deposit will be made.</param>
        /// <param name="amount">The amount to be deposited into the account.</param>
        /// <returns>
        /// Returns <c>true</c> if the deposit was successfully made; otherwise, returns <c>false</c>.
        /// </returns>
        /// <exception cref="AccountAlreadyClosedException">
        /// Thrown when the account is not active (closed).
        /// </exception>
        /// <exception cref="AccountNotExistException">
        /// Thrown when the account does not exist.
        /// </exception>
        public bool Deposit(int accountNo, double amount)
        {
            bool isDeposited = false;  // Flag to track whether the deposit was successful.
            AccountModel getAccount = null;

            // Retrieve the account from the repository using the provided account number.
            getAccount = AccountRepoImpl.GetAccountFromRepository(accountNo);

            Account account = null;
            account = AccountMapper.MapAccountToBusinessEntity(getAccount);
            // If the account exists in the repository, proceed with the deposit process.
            if (account != null)
            {
                // Check if the account is active; if not, throw an exception.
                if (!IsAccountActive(account))
                {
                    throw new AccountAlreadyClosedException("Account not Active");
                }
                else
                {
                    // Deposit the specified amount by adding it to the account's balance.
                    account.Balance += amount;
                    AccountRepoImpl.UpdateBalanceInRepository(accountNo, account.Balance);
                    // Set the flag to true indicating the deposit was successful.
                    isDeposited = true;
                }
            }
            else
            {
                // If the account does not exist in the repository, throw an exception.
                throw new AccountNotExistException("Account doesn't exist");
            }

            // Return whether the deposit was successful or not.
            return isDeposited;
        }
        /// <summary>
        /// Transfers a specified amount from one account to another if both accounts are active, 
        /// the transfer amount is within the allowed daily limit, and sufficient funds are available in the sender's account.
        /// </summary>
        /// <param name="transfer">An object containing the details of the transfer, including the sender's and receiver's accounts and the transfer amount.</param>
        /// <returns>
        /// Returns <c>true</c> if the transfer was successful; otherwise, returns <c>false</c>.
        /// </returns>
        /// <exception cref="AccountAlreadyClosedException">
        /// Thrown if either the sender's or receiver's account is not active.
        /// </exception>
        /// <exception cref="AccountNotExistException">
        /// Thrown if either the sender's or receiver's account does not exist.
        /// </exception>
        /// <exception cref="InsufficientFundsException">
        /// Thrown if the sender does not have enough funds for the transfer.
        /// </exception>
        public bool Transfer(Transfer transfer, string pinNumber)
        {
            bool isTransferred = false;  // Flag to track if the transfer was successful.
  
            AccountModel getSenderAccount = null;
            AccountModel getReceiverAccount = null;

            // Retrieve the sender's account from the repository.
            getSenderAccount = AccountRepoImpl.GetAccountFromRepository(transfer.FromAccount);

            // Retrieve the receiver's account from the repository.
            getReceiverAccount = AccountRepoImpl.GetAccountFromRepository(transfer.ToAccount);

            Account accountSender = null;  // Sender's account.
            Account accountReceiver = null;  // Receiver's account

            accountSender = AccountMapper.MapAccountToBusinessEntity(getSenderAccount);
            accountReceiver = AccountMapper.MapAccountToBusinessEntity(getReceiverAccount);


            // Check if the sender's account is active.
            if (IsAccountActive(accountSender))
            {
                // Check if the receiver's account is active.
                if (IsAccountActive(accountReceiver))
                {
                    if (CheckIfPinNumberIsValid(pinNumber, accountSender))
                    {
                        // Check if the transfer amount is within the sender's daily transfer limit.
                        if (CheckDailyTransferLimit(accountSender, transfer.Amount))
                        {
                            // Withdraw the transfer amount from the sender's account.
                            if (Withdraw(accountSender.AccountNo, transfer.Amount, accountSender.PinNumber))
                            {
                                // Deposit the transferred amount into the receiver's account.
                                if (Deposit(accountReceiver.AccountNo, transfer.Amount))
                                {
                                    // If both withdrawal and deposit were successful, mark the transfer as completed.
                                    isTransferred = true;
                                }
                            }
                        }
                        else
                        {
                            throw new DailyTransferLimitExceededException("Your transfer limit exceeded"); ;
                        }
                    }
                    else
                    {
                        throw new PinNumberInvalidException("PinNumber not valid");
                    }
                }
                else
                {
                    throw new AccountAlreadyClosedException("Receiver account is not active"); ;
                }
            }
            else
            {
                throw new AccountAlreadyClosedException("Sender account is not active"); ;
            }

            // Log the transfer activity.
            /* TransferLog log = new TransferLog();
             log.LogTransfer(transfer);*/
            TransferModel transferModel = AccountMapper.MapAccountToTransferModel(transfer);
            AccountRepoImpl.StoreIntoTransactionLog(transferModel);

            // Return whether the transfer was successful or not.
            return isTransferred;
        }
        protected bool CheckDailyTransferLimit(Account account, double amounttotransfer)
        {
            bool isAvailable = false;

            double DailyTransferLimit = AccountPrivilegeManager.GetPrivilegeLimit(account.Privilege);
            /*TransferLog log = new TransferLog();
            List<Transfer> transfers = log.GetTransfers(account);*/

            List<TransferModel> transferlogs = AccountRepoImpl.GetTransactionsFromLog(account.AccountNo);
            List<Transfer> transfers = AccountMapper.MapTransactionsToBusinessEntity(transferlogs); ;
            double TransferDone = 0.0;
            
            foreach (Transfer transfer in transfers)
            {
                TransferDone += transfer.Amount;
            }
            if (TransferDone + amounttotransfer < DailyTransferLimit)
            {
                isAvailable = true;
            }
            return isAvailable;
        }
        public double CheckBalance(int accountNumber, string pinNo)
        {
            double balanceAmount = 0.0;
            Account account = null;
            AccountModel getAccount = null;
            getAccount = AccountRepoImpl.GetAccountFromRepository(accountNumber);
            account = AccountMapper.MapAccountToBusinessEntity(getAccount);
            if (account != null)
            {
                if (account.PinNumber != pinNo)
                    throw new PinNumberInvalidException("Invalid Pin Number");
                balanceAmount = account.Balance;
            }
            else
            {
                throw new AccountNotExistException("Account doesn't exist");
            }

            return balanceAmount;
        }
        public bool Close(int accountNo, string pin)
        {
            bool isClosed = false;  // Initialize a flag to track if the account was successfully closed
            Account account = null;  // Initialize a variable to store the fetched account
            AccountModel getAccount = null;
           
            // Fetch the account from the repository or database using the provided account number
            getAccount = AccountRepoImpl.GetAccountFromRepository(accountNo);
            account = AccountMapper.MapAccountToBusinessEntity(getAccount);
            // Check if the account was found
            if (account != null)
            {
                // If the account is already closed (IsActive is false), throw an exception
                if (!account.IsActive)
                    throw new AccountAlreadyClosedException("Account already closed");
               
                if(account.PinNumber!=pin)
                    throw new PinNumberInvalidException("Not a Valid Pin Number");

                // If the account is still active, close it by setting IsActive to false
                account.IsActive = false;

                // Record the current date and time as the account's closure date
                account.ClosedDate = DateTime.Now;
                AccountRepoImpl.UpdateActiveStatusInRepository(accountNo, account.IsActive, account.ClosedDate);
                // Set the flag to true to indicate the account was successfully closed
                isClosed = true;
            }
            else
            {
                // If no account is found with the given account number, throw an exception
                throw new AccountNotExistException("Account doesn't exist");
            }

            // Return whether the account was successfully closed
            return isClosed;
        }
    }
}
