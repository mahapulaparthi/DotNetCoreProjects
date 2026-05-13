using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class PinNumberInvalidException : Exception
    {
        // Constructor that takes a message to describe the error when an invalid PIN number is encountered
        public PinNumberInvalidException(string message) : base(message) { }
    }

}
