using CMD.Clinics.API.DTOs.Clinics;
using CMD.Clinics.Repositories.Models.Clinics;

namespace CMD.Clinics.Repository.Services.Clinics
{
    /// <summary>
    /// Represents the interface for Clinic repository operations.
    /// Defines methods for storing clinic data, checking clinic existence, 
    /// retrieving the highest clinic code, and getting a paginated list of clinics.
    /// </summary>
    public interface IClinicRepository
    {
        /// <summary>
        /// Stores a new clinic record in the repository.
        /// </summary>
        /// <param name="clinicModel">The clinic model to be stored.</param>
        /// <returns>True if the clinic is successfully stored; otherwise, false.</returns>
        bool CreateClinic(ClinicModel clinicModel); // Stores the clinic data in the repository.

        /// <summary>
        /// Checks if a clinic with the specified name and branch already exists.
        /// </summary>
        /// <param name="Name">The name of the clinic.</param>
        /// <param name="Branch">The branch of the clinic.</param>
        /// <returns>True if the clinic exists; otherwise, false.</returns>
        bool CheckClinic(string Name, string Branch); // Checks if a clinic with the given name and branch already exists.

        /// <summary>
        /// Retrieves the highest clinic code from the repository.
        /// </summary>
        /// <returns>The highest clinic code as a nullable long. Returns null if no clinic code exists.</returns>
        long? GetHighestClinicCode(); // Gets the highest clinic code in the repository. Returns null if no code exists.

        /// <summary>
        /// Retrieves a paginated list of all clinics.
        /// </summary>
        /// <param name="pageNumber">The page number to retrieve.</param>
        /// <param name="pageSize">The number of clinics per page.</param>
        /// <returns>A list of clinics for the specified page.</returns>
        List<ClinicModel> GetAllClinics(int pageNumber, int pageSize); // Retrieves a paginated list of clinics.
    }

}
