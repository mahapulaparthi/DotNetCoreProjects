using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class AccountNotExistException : Exception
    {
        // Constructor that takes a message to describe the error when the account doesn't exist
        public AccountNotExistException(string message) : base(message) { }
    }

}
