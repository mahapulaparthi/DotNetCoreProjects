using CMD.Clinics.API.DTOs;
using CMD.Clinics.API.DTOs.Clinics;
namespace CMD.Clinics.Business.Services.Clinics
{
    /// <summary>
    /// Interface for clinic service that defines methods for managing clinics.
    /// </summary>
    public interface IClinicService
    {
        /// <summary>
        /// Adds a new clinic to the system.
        /// </summary>
        /// <param name="clinicDto">The DTO containing clinic details to be added.</param>
        /// <returns>A ClinicResponse containing the details of the newly added clinic.</returns>
        ClinicResponse AddClinic(ClinicDto clinicDto);

        /// <summary>
        /// Retrieves a paginated list of all clinics.
        /// </summary>
        /// <param name="pageNumber">The page number to fetch (used for pagination).</param>
        /// <param name="pageSize">The number of records per page (used for pagination).</param>
        /// <returns>A list of ClinicResponse objects representing the clinics on the requested page.</returns>
        List<ClinicResponse> GetAllClinics(int pageNumber, int pageSize);
    }

}
