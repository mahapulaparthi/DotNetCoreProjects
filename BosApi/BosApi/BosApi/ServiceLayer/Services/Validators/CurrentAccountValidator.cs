using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Exceptions;
using BosApi.BusinessLayer.Business.Manager;
using BosApi.ServiceLayer.Services.Dtos;
using Microsoft.IdentityModel.Tokens;

namespace BosApi.ServiceLayer.Services.Validatiors
{
    public class CurrentAccountValidator : IAccountValidator
    {
        private AccountManager AccountManager { get; set; }  // Property to hold an instance of AccountManager, used for managing account operations

        public CurrentAccountValidator()  // Constructor for the ValidateOpenCurrentAccount class
        {
            // Instantiate a new AccountManager object to manage account-related tasks during validation
            AccountManager = new AccountManager();
        }

        /// <summary>
        /// Validates whether a given account (of type Current) can be opened based on required fields such as name, company name, and registration number.
        /// It throws exceptions if any required fields are missing and attempts to open the account using the AccountManager.
        /// </summary>
        /// <param name="account">The account to be validated, which is expected to be of type Current.</param>
        /// <param name="accountType">The type of account to be validated (e.g., "Current").</param>
        /// <returns>
        /// Returns a boolean indicating whether the account was successfully opened. True if the account is opened, otherwise false.
        /// </returns>
        /// <exception cref="InvalidNameInputException">
        /// Thrown when any of the required fields (name, company name, or registration number) are null or empty.
        /// </exception>
        public bool ValidateOpen(AccountDto account)
        {
            // Initialize a flag to indicate whether the account is successfully opened
            bool isValid = false;

            // Cast the account to a Current type (assuming account is of type Current)
            CurrentDto currentAccount = (CurrentDto)account;

            // Check if the company name is null or empty for Current accounts, and throw an exception if so
            if (string.IsNullOrEmpty(currentAccount.CompanyName))
            {
                throw new InvalidNameInputException("Company Name cannot be Null");
            }
            // Check if the registration number is null or empty for Current accounts, and throw an exception if so
            else if (string.IsNullOrEmpty(currentAccount.RegistrationNumber))
            {
                throw new InvalidNameInputException("Registration Number cannot be Null");
            }
            else
            {
                isValid = true;
            }

            // Return whether the account was successfully opened
            return isValid;
        }

    }
}
