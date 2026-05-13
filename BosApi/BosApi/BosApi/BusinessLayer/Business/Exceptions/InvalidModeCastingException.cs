using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class InvalidModeCastingException : Exception
    {
        // Constructor that takes a message to describe the error when an invalid type casting is attempted
        public InvalidModeCastingException(string message) : base(message) { }
    }

}
