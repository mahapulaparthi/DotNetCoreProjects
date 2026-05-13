using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.ServiceLayer.Services.Validatiors
{
    public class AccountValidatorFactory
    {
        /// <summary>
        /// A static dictionary that holds the mapping between account types (as strings) and their corresponding validation implementations.
        /// The dictionary is populated in the static constructor with instances of validation classes for different account types.
        /// </summary>
        private static Dictionary<string, IAccountValidator> AccountValidationImpls = new Dictionary<string, IAccountValidator>();

        /// <summary>
        /// Static constructor for the AccountValidationFactory class.
        /// Initializes the AccountValidationImpls dictionary with instances of account validation implementations
        /// for different account types, such as Savings and Current accounts.
        /// </summary>
        static AccountValidatorFactory()
        {
            
            // Add the validation implementation for the Savings account to the dictionary
            AccountValidationImpls.Add("Savings", new SavingsAccountValidator());

            // Add the validation implementation for the Current account to the dictionary
            AccountValidationImpls.Add("Current", new CurrentAccountValidator());
        }

        /// <summary>
        /// Creates and returns the appropriate account validation implementation based on the provided account type.
        /// This method retrieves the validation implementation from the AccountValidationImpls dictionary using the specified account type.
        /// </summary>
        /// <param name="accountType">The type of account for which the validation implementation is to be created (e.g., "Savings", "Current").</param>
        /// <returns>
        /// An instance of the <see cref="IAccountValidator"/> corresponding to the provided account type.
        /// </returns>
        public static IAccountValidator Create(string accountType)
        {
            // Retrieve and return the validation implementation for the specified account type
            return AccountValidationImpls[accountType];
        }

    }
}
