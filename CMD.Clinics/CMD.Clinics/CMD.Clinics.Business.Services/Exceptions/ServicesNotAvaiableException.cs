using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Services.Exceptions
{
    /// <summary>
    /// Custom exception that is thrown when the requested services are not available.
    /// </summary>
    public class ServicesNotAvaiableException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ServicesNotAvaiableException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ServicesNotAvaiableException(string message) : base(message) { }
    }

}
