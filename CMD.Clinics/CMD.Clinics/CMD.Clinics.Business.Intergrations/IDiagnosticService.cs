using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Intergrations.Diagnostics
{
    /// <summary>
    /// Interface that defines the contract for checking if a diagnostic service is active.
    /// </summary>
    public interface IDiagnosticService
    {
        /// <summary>
        /// Checks if the diagnostic service is active based on the given service provider code.
        /// </summary>
        /// <param name="serviceProviderCode">The unique code of the service provider to check.</param>
        /// <returns>Returns true if the service provider is active, otherwise false.</returns>
        bool IsActive(string serviceProviderCode);
    }

}
