using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.API.DTOs.Clinics
{
    public class ClinicResponse
    {
        public string ClinicCode { get; set; } // Represents the unique identifier or code for the clinic

        public string Name { get; set; } // Represents the name of the clinic

        public string Branch { get; set; } // Represents the branch name of the clinic

        public ClinicAddressDto Address { get; set; } // Represents the address of the clinic, using AddressDto for detailed address information

        public ClinicContactDto Contact { get; set; } // Represents the contact information of the clinic, using ContactDto for detailed contact info

        public ClinicScheduleDto Schedule { get; set; } // Represents the clinic's operating schedules, using ClinicScheduleDto for each schedule entry

        public List<ClinicDepartmentDto> Departments { get; set; } // Represents the list of departments available at the clinic

        public string ServiceProviderCode { get; set; } // Represents the unique code of the service provider associated with the clinic

        public string ServiceProvider { get; set; } // Represents the name or identifier of the service provider associated with the clinic

        public List<ClinicServicesDto> Services { get; set; } // Represents a list of services provided by the clinic, using ServicesDto for each service

        public DateTime CreatedDate { get; set; } // Represents the date and time when the clinic record was created

        public string CreatedBy { get; set; } // Represents the user who created the clinic record
    }

}
