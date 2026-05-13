using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    class InvalidRegistrationNoException : Exception
    {
        // Constructor that takes a message to describe the error when an invalid registration number is encountered
        public InvalidRegistrationNoException(string message) : base(message) { }
    }

}
