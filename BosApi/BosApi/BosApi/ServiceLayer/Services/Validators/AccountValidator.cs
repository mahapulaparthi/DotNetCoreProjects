using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Entities.Transactions;
using BosApi.BusinessLayer.Business.Exceptions;
using BosApi.BusinessLayer.Business.Manager;
using BosApi.ServiceLayer.Services.Controllers;
using BosApi.ServiceLayer.Services.Dtos;

namespace BosApi.ServiceLayer.Services.Validatiors
{
    public class AccountValidator
    {
        // This field is an internal dependency that is likely assigned via constructor or dependency injection.
        // It's used for validating open account operations.
        internal IAccountValidator AccountValidatorimpl;

        // This property is used to manage account-related actions such as opening, closing, or updating accounts.
        // The AccountManager is most likely responsible for performing operations on accounts.
        private AccountManager AccountManager { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// The constructor is responsible for setting up the <see cref="AccountManager"/> object.
        /// </summary>
        public AccountValidator()
        {
            // Initialize the AccountManager object when an AccountController instance is created.
            AccountManager = new AccountManager();
        }

        /// <summary>
        /// Creates an instance of <see cref="IAccountValidator"/> based on the specified account type.
        /// This method uses the <see cref="AccountValidatorFactory"/> to instantiate the appropriate validation implementation.
        /// </summary>
        /// <param name="accountType">The type of account for which to create a validation implementation (e.g., "Checking", "Savings").</param>
        public void CreateIAccountValidator(string accountType)
        {
            try
            {
                // Use the AccountValidationFactory to create the appropriate validation implementation
                // based on the provided accountType.
                AccountValidatorimpl = AccountValidatorFactory.Create(accountType);
            }
            catch (Exception ex)
            {
                // Log the exception message if an error occurs during the creation of the validation implementation.
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Opens an account after validating the account details (name and pin number).
        /// Throws exceptions if the account details are invalid based on specific conditions.
        /// </summary>
        /// <param name="account">The <see cref="AccountModel"/> object containing the account details to be validated and opened.</param>
        /// <param name="accountType">The type of account (e.g., "Checking", "Savings") being opened.</param>
        /// <returns>True if the account is successfully opened; otherwise, false.</returns>
        /// <exception cref="InvalidNameInputException">Thrown when the account name contains non-alphabetic characters.</exception>
        /// <exception cref="PinNumberInvalidException">Thrown when the pin number is invalid (contains non-digit characters, starts with '0', or has incorrect length).</exception>
        public bool Open(AccountDto account)
        {
            bool isOpened = false;

            // Validate that the account name consists only of alphabetic characters.
            if (!CheckIsAlpha(account.Name))
            {
                throw new InvalidNameInputException("Name should be in alphabets and cannot be null");
            }
            // Validate that the pin number consists only of numeric digits.
            else if (!CheckIsNumeric(account.PinNumber))
            {
                throw new PinNumberInvalidException("Pin Number should contain only digits");
            }
            // Ensure the pin number does not start with '0'.
            else if (account.PinNumber[0] == '0')
            {
                throw new PinNumberInvalidException("Pin Number should not start with zero");
            }
            // Check if the pin number is exactly 4 digits long.
            else if (account.PinNumber.Length != 4)
            {
                throw new PinNumberInvalidException("Pin Number should contain 4 digits");
            }

            try
            {
                // Attempt to validate the account opening using the AccountValidationImpl instance.
                isOpened = AccountValidatorimpl.ValidateOpen(account);
            }
            catch (InvalidNameInputException ex)
            {
                // Rethrow the exception if it's related to invalid name input.
                throw new InvalidNameInputException(ex.Message);
            }
            catch (PinNumberInvalidException ex)
            {
                // Rethrow the exception if it's related to invalid pin number input.
                throw new PinNumberInvalidException(ex.Message);
            }

            // Return the result of the account opening validation.
            return isOpened;
        }

        /// <summary>
        /// Checks whether the provided account name contains only alphabetic characters.
        /// </summary>
        /// <param name="accountName">The name of the account to be validated.</param>
        /// <returns>True if the account name contains only alphabetic characters; otherwise, false.</returns>
        protected bool CheckIsAlpha(string accountName)
        {
            // Check if all characters in the account name are alphabetic using the All() method with char.IsLetter.
            if (!string.IsNullOrWhiteSpace(accountName) && accountName.All(c => char.IsLetter(c) || c == ' '))
            {
                return true;  // Return true if all characters are alphabetic.
            }

            return false;  // Return false if any character is not alphabetic.
        }

        /// <summary>
        /// Checks whether the provided pin number contains only numeric digits.
        /// </summary>
        /// <param name="pinNumber">The pin number to be validated.</param>
        /// <returns>True if the pin number contains only numeric digits; otherwise, false.</returns>
        protected bool CheckIsNumeric(string pinNumber)
        {
            // Iterate through each character in the pinNumber string
            foreach (char c in pinNumber)
            {
                // If any character is not a digit, return false
                if (!char.IsDigit(c))
                {
                    return false;  // Return false if a non-digit character is found
                }
            }

            // Return true if all characters in the pinNumber are digits
            return true;
        }

        /// <summary>
        /// Withdraws a specified amount from the account after validating the account number, amount, and pin number.
        /// Throws exceptions if the input is invalid or if the withdrawal operation fails.
        /// </summary>
        /// <param name="accountNumber">The account number from which the amount will be withdrawn.</param>
        /// <param name="amount">The amount to be withdrawn from the account.</param>
        /// <param name="pinNumber">The pin number for authentication.</param>
        /// <returns>True if the withdrawal is successful; otherwise, false.</returns>
        /// <exception cref="ArgumentException">Thrown when the account number is invalid or the withdrawal amount is zero or negative.</exception>
        /// <exception cref="PinNumberInvalidException">Thrown when the pin number is invalid (empty or null).</exception>
        /// <exception cref="AccountAlreadyClosedException">Thrown when attempting to withdraw from a closed account.</exception>
        /// <exception cref="AccountNotExistException">Thrown when the account does not exist.</exception>
        /// <exception cref="PinNumberInvalidException">Thrown when the pin number provided is incorrect.</exception>
        /// <exception cref="InSufficientFundException">Thrown when the account does not have sufficient funds for the withdrawal.</exception>
        public void Withdraw(int accountNumber, double amount, string pinNumber)
        {
            // Validate account number to ensure it's a valid, non-negative value
            if (accountNumber < 1000)
                throw new ArgumentException("Enter a valid Account Number.");
            // Validate withdrawal amount to ensure it's greater than zero
            else if (amount <= 0)
                throw new ArgumentException("Amount should be greater than zero.");
            // Validate pin number to ensure it's not null, empty, or whitespace
            else if (string.IsNullOrWhiteSpace(pinNumber))
            {
                throw new PinNumberInvalidException("Enter valid pin number");
            }
        }

        /// <summary>
        /// Deposits a specified amount into the given account after validating the account number and deposit amount.
        /// Throws exceptions if the input is invalid or if the deposit operation fails.
        /// </summary>
        /// <param name="accountNumber">The account number into which the amount will be deposited.</param>
        /// <param name="amount">The amount to be deposited into the account.</param>
        /// <returns>True if the deposit is successful; otherwise, false.</returns>
        /// <exception cref="ArgumentException">Thrown when the account number is invalid or the deposit amount is zero or negative.</exception>
        /// <exception cref="AccountAlreadyClosedException">Thrown when attempting to deposit into a closed account.</exception>
        /// <exception cref="AccountNotExistException">Thrown when the account does not exist.</exception>
        public void Deposit(int accountNumber, double amount)
        {
            // Check if the account number is valid (greater than or equal to 1000).
            if (accountNumber < 1000)
                throw new ArgumentException("Enter a valid Account Number.");

            // Check if the deposit amount is greater than zero.
            if (amount <= 0)
                throw new ArgumentException("Deposit Amount should be greater than zero.");
   
        }

        /// <summary>
        /// Transfers a specified amount from one account to another after validating the account numbers and transfer amount.
        /// Throws exceptions if the input is invalid or if the transfer operation fails.
        /// </summary>
        /// <param name="transfer">The <see cref="Transfer"/> object containing the details of the transfer, including the from and to accounts, and the amount.</param>
        /// <param name="pinNumber">The pin number used for authentication to ensure that the transfer is authorized.</param>
        /// <returns>True if the transfer is successful; otherwise, false.</returns>
        /// <exception cref="ArgumentException">Thrown when the account numbers are invalid (less than 1000) or the transfer amount is zero or negative.</exception>
        /// <exception cref="AccountAlreadyClosedException">Thrown when attempting to transfer from or to a closed account.</exception>
        public void Transfer(TransferDto transfer, string pinNumber)
        {
            if (transfer.FromAccount == transfer.ToAccount)
                throw new ArgumentException("From Account and To account cannot be same");
            
            // Check if the account numbers for both the from and to accounts are valid (greater than or equal to 1000)
            if (transfer.FromAccount < 1000 || transfer.ToAccount < 1000)
                throw new ArgumentException("Account Numbers entered are incorrect.");

            // Check if the transfer amount is valid (greater than zero)
            if (transfer.Amount <= 0)
                throw new ArgumentException("Amount should be greater than zero.");
        }

        /// <summary>
        /// Checks the balance of the specified account after validating the account number and pin number.
        /// Throws exceptions if the account is invalid or closed, and returns the balance amount if successful.
        /// </summary>
        /// <param name="accountNumber">The account number whose balance is to be checked.</param>
        /// <param name="pinNo">The pin number used for authentication of the account.</param>
        /// <returns>The balance amount of the account if the account is valid and accessible, otherwise 0.0.</returns>
        /// <exception cref="AccountAlreadyClosedException">Thrown when attempting to check the balance of a closed account.</exception>
        /// <exception cref="AccountNotExistException">Thrown when the account does not exist.</exception>
        public double CheckBalance(int accountNumber, string pinNo)
        {
            // Initialize the result to false, assuming the account is not closed initially
            double balanceAmount = 0.0;

            // Check if the account number is valid (must be 1000 or greater)
            if (accountNumber < 1000)
            {
                // If account number is invalid, print an error message and do not proceed with checking the balance
                Console.WriteLine("Account Number entered is incorrect");
            }
            else
            {
                // Try to get the balance from AccountManager
                try
                {
                    // Call the AccountManager to attempt to retrieve the balance amount
                    balanceAmount = AccountManager.CheckBalance(accountNumber, pinNo);
                }
                catch (AccountAlreadyClosedException ex)
                {
                    // Handle the case where the account is already closed by printing the exception message
                    throw new AccountAlreadyClosedException(ex.Message);
                }
                catch (AccountNotExistException ex)
                {
                    // Handle the case where the account does not exist by printing the exception message
                    throw new AccountNotExistException("Account doesn't exist"); ;
                }
            }

            // Return the result: the balance amount if the account was successfully accessed, 0.0 otherwise
            return balanceAmount;
        }

        /// <summary>
        /// Closes the specified account after validating the account number.
        /// Throws exceptions if the account number is invalid or if the account cannot be closed.
        /// </summary>
        /// <param name="accountNumber">The account number to be closed.</param>
        /// <returns>True if the account was successfully closed; otherwise, false.</returns>
        /// <exception cref="ArgumentException">Thrown when the account number is invalid (less than 1000).</exception>
        /// <exception cref="AccountAlreadyClosedException">Thrown when attempting to close an already closed account.</exception>
        /// <exception cref="AccountNotExistException">Thrown when the account does not exist.</exception>
        public void Close(int accountNumber,string pin)
        {
            // Validate if the account number is greater than or equal to 1000
            if (accountNumber < 1000)
                // If the account number is invalid, throw an exception
                throw new ArgumentException("Account Number entered is incorrect.");
        }
    }
}
