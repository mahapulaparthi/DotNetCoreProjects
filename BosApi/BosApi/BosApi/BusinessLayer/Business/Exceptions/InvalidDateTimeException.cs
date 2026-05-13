using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class InvalidDateTimeException : Exception
    {
        // Constructor that takes a message to describe the error when an invalid date/time is encountered
        public InvalidDateTimeException(string message) : base(message) { }
    }

}
