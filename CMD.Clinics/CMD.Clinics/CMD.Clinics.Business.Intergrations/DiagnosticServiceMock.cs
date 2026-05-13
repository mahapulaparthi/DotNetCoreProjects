using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Intergrations.Diagnostics
{
    /// <summary>
    /// Mock implementation of the IDiagnosticService used for testing or simulation purposes.
    /// </summary>
    public class DiagnosticServiceMock : IDiagnosticService
    {
        /// <summary>
        /// Simulates checking if a diagnostic service is active.
        /// </summary>
        /// <param name="serviceProviderCode">The service provider code to check.</param>
        /// <returns>Returns true to simulate that the service is active.</returns>
        public bool IsActive(string serviceProviderCode)
        {
            // Log to console indicating the mock service is being used
            Console.WriteLine($"Mock service: Diagnostic Service {serviceProviderCode} is active.");

            // Return true as static mock data to simulate the service being active
            return true; // Static mock data
        }
    }

}
