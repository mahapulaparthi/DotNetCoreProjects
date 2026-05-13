using CMD.Clinics.API.DTOs.Clinics;
using System.ComponentModel.DataAnnotations;

namespace CMD.Clinics.API.DTOs
{
    public class ClinicDto
    {
        [Required(ErrorMessage = "Clinic Name is Required.")] // Ensures that the Name of the clinic is provided and not empty
        public string Name { get; set; }

        [Required(ErrorMessage = "Branch Name is Required.")] // Ensures that the Branch of the clinic is provided and not empty
        public string Branch { get; set; }

        [Required(ErrorMessage = "Contact Information is Required")] // Ensures that ContactDto (contact information) is provided and not null
        public ClinicContactDto Contact { get; set; }

        [Required(ErrorMessage = "Address is Required")] // Ensures that the AddressDto (address) is provided and not null
        public ClinicAddressDto Address { get; set; }

        [Required(ErrorMessage = "Clinic Timings is Required")] // Ensures that the list of ClinicScheduleDto (schedules) is provided and not empty
        public ClinicScheduleDto Schedule { get; set; }

        //public List<ClinicDepartmentDto> Departments { get; set; } // Optional: Represents the departments associated with the clinic

        public string ServiceProviderCode { get; set; } // Represents the code of the service provider (optional)

        public string ServiceProvider { get; set; } // Represents the name or identifier of the service provider (optional)

        public List<ClinicServicesDto> Services { get; set; } // Represents a list of services provided by the clinic (optional)

        //public DateTime CreatedDate { get; set; } // Represents the date and time when the clinic record was created

        //public string CreatedBy { get; set; } // Represents the user who created the clinic record
    }

}
