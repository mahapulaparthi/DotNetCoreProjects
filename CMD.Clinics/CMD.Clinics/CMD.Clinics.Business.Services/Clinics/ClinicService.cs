using AutoMapper;
using CMD.Clinics.API.DTOs;
using CMD.Clinics.API.DTOs.Clinics;
using CMD.Clinics.Business.Intergrations.Diagnostics;
using CMD.Clinics.Business.Services.Exceptions;
using CMD.Clinics.Repositories.Models.Clinics;
using CMD.Clinics.Repository.Services.Clinics;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Business.Services.Clinics
{

    /// <summary>
    /// Service for handling clinic-related operations such as adding a new clinic, 
    /// and retrieving all clinics with pagination.
    /// </summary>
    public class ClinicService : IClinicService
    {
        private readonly IMapper _mapper; // AutoMapper instance for mapping between DTOs and models.
        private IClinicRepository _clinicRepository; // Repository for interacting with the clinic data.
        private static long clinicCodeCounter; // Counter for generating unique clinic codes.

        /// <summary>
        /// Initializes a new instance of the ClinicService class.
        /// </summary>
        /// <param name="mapper">The AutoMapper instance used for mapping DTOs to models.</param>
        /// <param name="clinicRepository">The repository used to access clinic data.</param>
        public ClinicService(IMapper mapper, IClinicRepository clinicRepository)
        {
            this._mapper = mapper; // Assign AutoMapper instance.
            this._clinicRepository = clinicRepository; // Assign clinic repository.
            clinicCodeCounter = _clinicRepository.GetHighestClinicCode() ?? 1000; // Initialize clinicCodeCounter with the highest code from the repository.
        }

        /// <summary>
        /// Adds a new clinic after validating the provided data.
        /// </summary>
        /// <param name="clinicDto">The clinic data transfer object containing clinic details.</param>
        /// <returns>A response containing the details of the added clinic.</returns>
        /// <exception cref="ClinicAlreadyExistsException">Thrown if a clinic with the same name and branch already exists.</exception>
        /// <exception cref="ServiceProviderNotActiveException">Thrown if the specified service provider is not active.</exception>
        /// <exception cref="ServicesNotAvaiableException">Thrown if the services offered are not available.</exception>
        /// <exception cref="ActivationException">Thrown if the clinic cannot be activated.</exception>
        /// <exception cref="ClinicNotStoredException">Thrown if the clinic cannot be stored in the database.</exception>
        public ClinicResponse AddClinic(ClinicDto clinicDto)
        {
            bool isExists = false; // Flag to check if the clinic already exists.
            bool isActive = false; // Flag to check if the service provider is active.
            bool isAvailable = false; // Flag to check if the services are available.
            bool isActivated = false; // Flag to check if the clinic can be activated.
            bool isStored = false; // Flag to check if the clinic is stored successfully.
            ClinicModel clinicModel = null; // To hold the mapped clinic model.
            ClinicResponse clinic = null; // To hold the final clinic response.

            // Check if a clinic with the same name and branch already exists.
            isExists = _clinicRepository.CheckClinic(clinicDto.Name, clinicDto.Branch);

            if (!isExists)
            {
                // Check if the service provider is active.
                isActive = CheckServiceProvider(clinicDto.ServiceProviderCode);
                if (isActive)
                {
                    // Check if the offered services are available.
                    isAvailable = CheckServicesOfferedAvailability(clinicDto.Services);
                    if (isAvailable)
                    {
                        // Map the clinic DTO to the clinic model.
                        clinicModel = _mapper.Map<ClinicModel>(clinicDto);

                        // Try to activate the clinic.
                        isActivated = ActivateClinic(clinicModel);
                        if (isActivated)
                        {
                            // Store the clinic in the repository.
                            isStored = _clinicRepository.CreateClinic(clinicModel); 
                        }
                        else
                        {
                            throw new ActivationException("Clinic cannot be Activated"); // Throw exception if activation fails.
                        }
                        if (isStored)
                        {
                            // Map the stored clinic model to clinic response.
                            clinic = _mapper.Map<ClinicResponse>(clinicModel);
                        }
                        else
                        {
                            throw new ClinicNotStoredException("Clinic is not stored in database"); // Throw exception if clinic is not stored.
                        }
                    }
                    else
                    {
                        throw new ServicesNotAvaiableException("Services Offered are not available"); // Throw exception if services are not available.
                    }
                }
                else
                {
                    throw new ServiceProviderNotActiveException("ServiceProvider is not Active"); // Throw exception if service provider is not active.
                }
            }
            else
            {
                throw new ClinicAlreadyExistsException("Clinic already exists"); // Throw exception if clinic already exists.
            }
            return clinic; // Return the clinic response if everything is successful.
        }

        /// <summary>
        /// Checks if the service provider is active.
        /// </summary>
        /// <param name="serviceProviderCode">The code for the service provider to be checked.</param>
        /// <returns>True if the service provider is active, false otherwise.</returns>
        protected bool CheckServiceProvider(string serviceProviderCode)
        {
            IDiagnosticService diagnosticService = DiagnosticServiceFactory.Create("Mock"); // Use "Mock" service in testing, replace with real service in production.
            bool isDiagnosticServiceActive = diagnosticService.IsActive(serviceProviderCode); // Check if the service provider is active.
            return true; // For this mock implementation, always return true.
        }

        /// <summary>
        /// Checks if the services offered are available.
        /// </summary>
        /// <param name="Services">A list of services to check availability for.</param>
        /// <returns>True if services are available, false otherwise.</returns>
        protected bool CheckServicesOfferedAvailability(List<ClinicServicesDto> Services)
        {
            return true; // For now, always return true as this is a mock implementation.
        }

        /// <summary>
        /// Activates the clinic by assigning a unique code and setting its status to active.
        /// </summary>
        /// <param name="clinic">The clinic model to be activated.</param>
        /// <returns>True if the clinic was successfully activated, false otherwise.</returns>
        protected bool ActivateClinic(ClinicModel clinic)
        {
            string uniqueCode = "CMDCL"; // Prefix for the clinic code.
            string newClinicCode = uniqueCode + (++clinicCodeCounter); // Generate a new clinic code.
            clinic.ClinicCode = newClinicCode; // Assign the new clinic code.
            clinic.Status = true; // Set the clinic status to active.
            return clinic.Status; // Return the status.
        }

        /// <summary>
        /// Retrieves a paginated list of clinics.
        /// </summary>
        /// <param name="pageNumber">The page number to fetch.</param>
        /// <param name="pageSize">The number of records per page.</param>
        /// <returns>A list of ClinicResponse objects representing the clinics for the requested page.</returns>
        /// <exception cref="ClinicsEmptyException">Thrown if no clinics are found.</exception>
        public List<ClinicResponse> GetAllClinics(int pageNumber, int pageSize)
        {
            List<ClinicResponse> clinicResponses = new List<ClinicResponse>(); // List to hold the clinic responses.
            List<ClinicModel> clinics = null; // List to hold the clinic models.

            clinics = _clinicRepository.GetAllClinics(pageNumber, pageSize); // Fetch the clinics from the repository.

            if (clinics != null)
            {
                foreach (ClinicModel clinic in clinics)
                {
                    // Map each clinic model to a clinic response.
                    ClinicResponse clinicResponse = _mapper.Map<ClinicResponse>(clinic);
                    clinicResponses.Add(clinicResponse); // Add the mapped response to the list.
                }
            }
            else
            {
                throw new ClinicsEmptyException("No Data Available"); // Throw exception if no clinics are available.
            }
            return clinicResponses; // Return the list of clinic responses.
        }
    }

}
