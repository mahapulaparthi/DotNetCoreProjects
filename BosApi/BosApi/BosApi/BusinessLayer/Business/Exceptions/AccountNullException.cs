using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class AccountNullException : Exception
    {
        // Constructor that takes a message to describe the error when the account is null
        public AccountNullException(string message) : base(message) { }
    }

}
