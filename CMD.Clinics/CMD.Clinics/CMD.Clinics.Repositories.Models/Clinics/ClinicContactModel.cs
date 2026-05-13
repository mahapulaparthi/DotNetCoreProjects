using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Repositories.Models.Clinics
{
    public class ClinicContactModel
    {
        [Key] // Marks ContactId as the primary key for the ContactModel
        public long ContactId { get; set; }

        public string PrimaryContact { get; set; } // Represents the primary contact phone number for the clinic

        public string EmergencyContact { get; set; } // Represents the emergency contact phone number for the clinic

        public string WhatsAppNumber { get; set; } // Represents the WhatsApp number for contacting the clinic (optional)

        public string Email { get; set; } // Represents the email address for contacting the clinic

        public long ClinicId { get; set; } // Foreign key: Represents the ID of the associated clinic

        public ClinicModel Clinic { get; set; } // Navigation property: Represents the clinic associated with this contact information
    }

}
