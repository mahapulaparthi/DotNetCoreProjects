using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Intergrations.Diagnostics
{
    /// <summary>
    /// Custom exception class that is thrown when an invalid choice is made in the context of the application.
    /// </summary>
    public class InvalidChoiceException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidChoiceException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public InvalidChoiceException(string message) : base(message) { }
    }

}
