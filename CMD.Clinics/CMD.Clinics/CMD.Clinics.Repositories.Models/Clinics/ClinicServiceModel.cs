using System.ComponentModel.DataAnnotations;

namespace CMD.Clinics.Repositories.Models.Clinics
{
    public class ClinicServiceModel
    {
        [Key] // Marks ServiceId as the primary key for the ServiceModel
        public long ServiceId { get; set; }

        public string ServiceType { get; set; } // Represents the type of service (e.g., Consultation, X-Ray, Blood Test)

        //public bool IsActive { get; set; } // Represents whether the service is active (true) or inactive (false)

        public long ClinicId { get; set; } // Foreign key: Represents the ID of the associated clinic

        public ClinicModel Clinic { get; set; } // Navigation property: Represents the clinic associated with this service
    }

}
