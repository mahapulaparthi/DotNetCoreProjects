using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class InvalidGenderException : Exception
    {
        // Constructor that takes a message to describe the error when an invalid gender is encountered
        public InvalidGenderException(string message) : base(message) { }
    }

}
