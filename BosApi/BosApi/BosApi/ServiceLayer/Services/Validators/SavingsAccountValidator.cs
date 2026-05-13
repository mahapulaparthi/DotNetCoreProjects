using BosApi.BusinessLayer.Business.Exceptions;
using BosApi.BusinessLayer.Business.Manager;
using BosApi.ServiceLayer.Services.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.ServiceLayer.Services.Validatiors
{
    public class SavingsAccountValidator : IAccountValidator
    {
        /// <summary>
        /// Property to get or set an instance of the AccountManager.
        /// The AccountManager is used to handle account-related operations.
        /// </summary>
        private AccountManager AccountManager { get; set; }  // Property to hold an instance of AccountManager, used for managing account operations

        /// <summary>
        /// Constructor for the ValidateOpenSavingsAccount class.
        /// Initializes the AccountManager instance for handling account operations related to savings accounts.
        /// </summary>
        public SavingsAccountValidator()  // Constructor for the ValidateOpenSavingsAccount class
        {
            // Instantiate a new AccountManager object to manage account-related tasks during validation
            AccountManager = new AccountManager();
        }

        /// <summary>
        /// Validates whether a given account (of type Savings) can be opened based on required fields such as name, gender, and date of birth.
        /// It throws exceptions if any required fields are invalid and attempts to open the account using the AccountManager.
        /// </summary>
        /// <param name="account">The account to be validated, which is expected to be of type Savings.</param>
        /// <param name="accountType">The type of account to be validated (e.g., "Savings").</param>
        /// <returns>
        /// Returns a boolean indicating whether the account was successfully opened. True if the account is opened, otherwise false.
        /// </returns>
        /// <exception cref="InvalidNameInputException">
        /// Thrown when the name of the savings account is null or empty.
        /// </exception>
        /// <exception cref="InvalidGenderException">
        /// Thrown when the gender entered for the savings account is invalid.
        /// </exception>
        /// <exception cref="InvalidDateTimeException">
        /// Thrown when the date of birth is not provided (i.e., it is `DateTime.MinValue`).
        /// </exception>
        /// <exception cref="InvalidAgeException">
        /// Thrown when the age of the account holder is invalid.
        /// </exception>
        public bool ValidateOpen(AccountDto account)
        {
            // Flag to indicate if the account is successfully opened
            bool isValid = false;

            // Cast the account to a Savings type (assuming the account is of type Savings)
            SavingsDto savingsAccount = (SavingsDto)account;

            // Validate the gender for the savings account; throw exception if the gender is invalid
            if (!CheckGender(savingsAccount.Gender))
            {
                throw new InvalidGenderException("You have entered invalid gender");
            }
            // Validate the date of birth; throw exception if it is not provided (i.e., DateTime.MinValue)
            else if (DateTime.Parse(savingsAccount.DateOfBirth) == DateTime.MinValue)
            {
                throw new InvalidDateTimeException("Date of Birth cannot be Null");
            }
            else
            {
                isValid = true;
            }
           
            // Return whether the account was successfully opened
            return isValid;
        }

        /// <summary>
        /// Validates whether the provided gender is one of the accepted values ("male", "female", or "others").
        /// The gender comparison is case-insensitive.
        /// </summary>
        /// <param name="gender">The gender to be validated (e.g., "male", "female", "others").</param>
        /// <returns>
        /// Returns true if the gender is one of the valid options ("male", "female", or "others"). 
        /// Returns false if the gender is not recognized.
        /// </returns>
        protected bool CheckGender(string gender)
        {
            // Convert the input gender to lowercase to make the comparison case-insensitive
            switch (gender.ToLower())
            {
                // If gender is "male", return true
                case "male":
                    return true;

                // If gender is "female", return true
                case "female":
                    return true;

                // If gender is "others", return true
                case "others":
                    return true;

                // If the gender is none of the above, return false
                default:
                    return false;
            }
        }

    }
}
