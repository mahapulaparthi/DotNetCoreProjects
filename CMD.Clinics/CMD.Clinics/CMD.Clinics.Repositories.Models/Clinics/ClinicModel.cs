using CMD.Clinics.API.DTOs.Clinics;
using System.ComponentModel.DataAnnotations;

namespace CMD.Clinics.Repositories.Models.Clinics
{
    public class ClinicModel
    {
        [Key] // Marks ClinicId as the primary key for the ClinicModel
        public long ClinicId { get; set; }

        [Required] // Ensures that ClinicCode is provided and not null or empty
        public string ClinicCode { get; set; }

        public string Name { get; set; } // Represents the name of the clinic

        public string Branch { get; set; } // Represents the branch of the clinic (e.g., Main Branch, Sub-Branch)

        [Required] // Ensures that the Contact information is provided and not null
        public ClinicContactModel Contact { get; set; }

        [Required] // Ensures that the Address is provided and not null
        public ClinicAddressModel Address { get; set; }

        [Required] // Ensures that Clinic schedules are provided and not empty
        public ClinicScheduleModel Schedule { get; set; }

        //public List<ClinicDepartmentModel> Departments { get; set; } // Represents the departments in the clinic (optional)

        public string ServiceProviderCode { get; set; } // Represents the code of the service provider associated with the clinic

        public string ServiceProvider { get; set; } // Represents the name of the service provider

        public List<ClinicServiceModel> Services { get; set; } // Represents a list of services offered by the clinic (optional)

        //public DateTime CreatedDate { get; set; } // Represents the date and time when the clinic record was created

        //public string CreatedBy { get; set; } // Represents the user who created the clinic record

        public bool Status { get; set; } // Represents whether the clinic is active (true) or inactive (false)

        // The following lines are commented out, likely representing potential future additions or relationships
        // public IdentificationInfoModel IdentificationInfo { get; set; } 
        // public ICollection<ClinicScheduleModel> Schedules { get; set; }
        // public ICollection<AssetModel> Assets { get; set; }
        // public ICollection<DepartmentModel> Departments { get; set; }
        // public ICollection<DocumentModel> Documents { get; set; }
        // public ICollection<RatingAndReviewModel> RatingAndReviews { get; set; }
        // public ICollection<AppointmentModel> Appointments { get; set; }
    }

}
