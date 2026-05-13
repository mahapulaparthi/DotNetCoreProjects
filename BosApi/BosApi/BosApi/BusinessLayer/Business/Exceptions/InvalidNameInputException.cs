using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class InvalidNameInputException : Exception
    {
        // Constructor that takes a message to describe the error when an invalid name input is provided
        public InvalidNameInputException(string message) : base(message) { }
    }

}
