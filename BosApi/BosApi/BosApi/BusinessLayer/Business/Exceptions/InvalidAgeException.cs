using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    class InvalidAgeException : Exception
    {
        // Constructor that takes a message to describe the error when an invalid age is encountered
        public InvalidAgeException(string message)
        : base(message) // Passes the error message to the base Exception class
        {
        }
    }

}
