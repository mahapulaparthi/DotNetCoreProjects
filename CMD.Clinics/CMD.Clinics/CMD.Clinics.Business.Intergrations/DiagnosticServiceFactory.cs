using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Intergrations.Diagnostics
{
    /// <summary>
    /// Factory class for creating instances of the IDiagnosticService.
    /// </summary>
    public class DiagnosticServiceFactory
    {
        /// <summary>
        /// Creates an instance of the IDiagnosticService based on the provided choice.
        /// </summary>
        /// <param name="choice">The choice that determines which implementation of IDiagnosticService to create.</param>
        /// <returns>An instance of IDiagnosticService (either a real service or a mock service).</returns>
        /// <exception cref="InvalidChoiceException">Thrown when the provided choice is invalid.</exception>
        public static IDiagnosticService Create(string choice)
        {
            // If the choice is "Service", return a real DiagnosticService instance
            if (choice == "Service")
            {
                return new DiagnosticService(); // Return real service
            }
            // If the choice is "Mock", return a mock DiagnosticService instance
            else if (choice == "Mock")
            {
                return new DiagnosticServiceMock(); // Return mock service
            }
            else
            {
                // If the choice is invalid, throw an exception
                throw new InvalidChoiceException("Invalid choice for DiagnosticService creation.");
            }
        }
    }

}
