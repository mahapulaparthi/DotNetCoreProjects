using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Services.Exceptions
{
    /// <summary>
    /// Custom exception class that is thrown when there are no clinics available.
    /// </summary>
    public class ClinicsEmptyException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClinicsEmptyException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ClinicsEmptyException(string message) : base(message) { }
    }

}
