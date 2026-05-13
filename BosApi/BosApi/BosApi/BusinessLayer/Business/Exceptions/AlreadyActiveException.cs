using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class AlreadyActiveException : Exception
    {
        // Constructor that takes a message to describe the error when an action is attempted on an already active entity
        public AlreadyActiveException(string message)
        : base(message) // Passes the error message to the base Exception class
        {
        }
    }

}
