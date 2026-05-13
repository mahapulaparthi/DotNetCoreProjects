using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.API.DTOs.Clinics
{
    public class ClinicContactDto
    {
        [Required(ErrorMessage = "Primary Contact is Required.")] // Ensures that the PrimaryContact is provided and not empty
        [Phone(ErrorMessage = "Phone number is not in a valid format.")] // Ensures that the PrimaryContact is a valid phone number format
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Phone number should be 10 digits.")] // Enforces the phone number length to be between 10 and 15 digits
        public string PrimaryContact { get; set; }

        [Required(ErrorMessage = "Emergency Phone number is required.")] // Ensures that the EmergencyContact is provided and not empty
        [Phone(ErrorMessage = "Phone number is not in a valid format.")] // Ensures that the EmergencyContact is a valid phone number format
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Phone number should be 10 digits.")] // Enforces the emergency phone number length to be between 10 and 15 digits
        public string EmergencyContact { get; set; }

        public string WhatsAppNumber { get; set; } // Represents the WhatsApp contact number (optional)

        [Required(ErrorMessage = "Email is required.")] // Ensures that the Email is provided and not empty
        [EmailAddress(ErrorMessage = "The email address is not in a valid format.")] // Ensures that the Email is in a valid email format
        public string Email { get; set; }
    }

}
