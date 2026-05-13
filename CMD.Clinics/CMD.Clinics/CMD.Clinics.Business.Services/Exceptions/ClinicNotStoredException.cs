using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Services.Exceptions
{
    /// <summary>
    /// Custom exception class that is thrown when a clinic could not be stored in the database.
    /// </summary>
    public class ClinicNotStoredException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClinicNotStoredException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ClinicNotStoredException(string message) : base(message) { }
    }

}
