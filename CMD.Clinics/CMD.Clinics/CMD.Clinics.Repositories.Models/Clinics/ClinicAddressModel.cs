using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Repositories.Models.Clinics
{
    public class ClinicAddressModel
    {
        [Key] // Marks AddressId as the primary key for the AddressModel
        public long AddressId { get; set; }

        public string StreetName { get; set; } // Represents the street name of the address

        public string City { get; set; } // Represents the city of the address

        public string State { get; set; } // Represents the state of the address

        public string Country { get; set; } // Represents the country of the address

        public string PostalCode { get; set; } // Represents the postal code of the address

        public long ClinicId { get; set; } // Foreign key: Represents the ID of the associated clinic

        public ClinicModel Clinic { get; set; } // Navigation property: Represents the clinic associated with this address
    }

}
