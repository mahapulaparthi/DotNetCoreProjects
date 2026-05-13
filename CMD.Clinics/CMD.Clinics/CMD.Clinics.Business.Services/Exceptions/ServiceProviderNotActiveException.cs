using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Services.Exceptions
{
    /// <summary>
    /// Custom exception that is thrown when a service provider is not active.
    /// </summary>
    public class ServiceProviderNotActiveException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceProviderNotActiveException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ServiceProviderNotActiveException(string message) : base(message) { }
    }

}
