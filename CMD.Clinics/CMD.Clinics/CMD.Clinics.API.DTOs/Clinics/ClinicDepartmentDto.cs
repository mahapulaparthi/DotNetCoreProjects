using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.API.DTOs.Clinics
{
    public class ClinicDepartmentDto
    {
        public string DepartmentName { get; set; } // Represents the name of the department

        public string HeadOfDepartment { get; set; } // Represents the name of the head of the department

        public bool DepartmentStatus { get; set; } // Represents the status of the department (e.g., active or inactive)
    }

}
