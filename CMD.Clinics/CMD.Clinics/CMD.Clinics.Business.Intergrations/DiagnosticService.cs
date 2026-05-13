using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Intergrations.Diagnostics
{
    /// <summary>
    /// Service for interacting with a diagnostic microservice to check if a diagnostic center is active.
    /// </summary>
    public class DiagnosticService : IDiagnosticService
    {
        /// <summary>
        /// Checks whether a diagnostic center is active by calling a microservice.
        /// </summary>
        /// <param name="serviceProviderCode">The service provider code for the diagnostic center to check.</param>
        /// <returns>True if the diagnostic center is active, false otherwise.</returns>
        public bool IsActive(string serviceProviderCode)
        {
            // Simulate calling an external microservice or API to check if the diagnostic center is active
            Console.WriteLine($"Calling the microservice to check if Diagnostic center {serviceProviderCode} is active...");

            // Simulating the response, returning 'true' to indicate the diagnostic center is active
            return true; // Simulated response
        }
    }

}
