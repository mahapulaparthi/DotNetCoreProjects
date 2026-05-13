using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class AccountAlreadyClosedException : Exception
    {
        // Constructor that takes a message to describe the error
        public AccountAlreadyClosedException(string message) : base(message) { }
    }

}
