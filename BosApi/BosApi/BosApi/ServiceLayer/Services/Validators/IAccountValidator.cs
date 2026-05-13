
using BosApi.ServiceLayer.Services.Dtos;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.ServiceLayer.Services.Validatiors
{
    public interface IAccountValidator
    {
        /// <summary>
        /// Validates whether the provided account can be opened based on the account type.
        /// </summary>
        /// <param name="account">The account to be validated.</param>
        /// <param name="accountType">The type of account being validated (e.g., "Savings", "Current").</param>
        /// <returns>True if the account can be opened, otherwise false.</returns>
        bool ValidateOpen(AccountDto account);
    }

}
