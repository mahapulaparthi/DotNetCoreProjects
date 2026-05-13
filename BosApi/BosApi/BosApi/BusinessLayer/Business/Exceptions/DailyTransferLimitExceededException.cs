using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class DailyTransferLimitExceededException : Exception
    {
        // Constructor that takes a message to describe the error when the daily transfer limit is exceeded
        public DailyTransferLimitExceededException(string message) : base(message) { }
    }

}
