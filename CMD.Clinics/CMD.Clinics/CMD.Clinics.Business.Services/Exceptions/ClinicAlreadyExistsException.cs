using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Services.Exceptions
{
    /// <summary>
    /// Custom exception class that is thrown when an attempt is made to add a clinic that already exists in the system.
    /// </summary>
    public class ClinicAlreadyExistsException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClinicAlreadyExistsException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ClinicAlreadyExistsException(string message) : base(message) { }
    }

}
