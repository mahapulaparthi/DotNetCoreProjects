using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class InSufficientFundException : Exception
    {
        // Constructor that takes a message to describe the error when there are insufficient funds
        public InSufficientFundException(string message) : base(message) { }
    }

}
