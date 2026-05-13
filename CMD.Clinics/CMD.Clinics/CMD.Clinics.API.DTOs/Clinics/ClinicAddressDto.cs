using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.API.DTOs.Clinics
{
    public class ClinicAddressDto
    {
        [Required(ErrorMessage = "Street Name is required.")] // Ensures that StreetName is provided and not empty
        public string StreetName { get; set; }

        [Required(ErrorMessage = "City is required.")] // Ensures that City is provided and not empty
        public string City { get; set; }

        [Required(ErrorMessage = "State is required.")] // Ensures that State is provided and not empty
        public string State { get; set; }

        [Required(ErrorMessage = "Country is required.")] // Ensures that Country is provided and not empty
        public string Country { get; set; }

        [Required(ErrorMessage = "Postal Code is required.")] // Ensures that PostalCode is provided and not empty
        public string PostalCode { get; set; }
    }


}
