using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Services.Exceptions
{
    /// <summary>
    /// Custom exception class that is thrown when an invalid page number is provided.
    /// </summary>
    public class InvalidPageNumberException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidPageNumberException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public InvalidPageNumberException(string message) : base(message) { }
    }

}
