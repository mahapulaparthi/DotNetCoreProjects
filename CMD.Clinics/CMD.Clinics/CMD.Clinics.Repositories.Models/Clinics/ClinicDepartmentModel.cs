using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Repositories.Models.Clinics
{
    public class ClinicDepartmentModel
    {
        [Key] // Marks DepartmentId as the primary key for the DepartmentModel
        public long DepartmentId { get; set; }

        public string DepartmentName { get; set; } // Represents the name of the department (e.g., Cardiology, Neurology)

        public string HeadOfDepartment { get; set; } // Represents the name of the head of the department

        public bool DepartmentStatus { get; set; } // Represents the status of the department (true for active, false for inactive)

        public long ClinicId { get; set; } // Foreign key: Represents the ID of the associated clinic

        public ClinicModel Clinic { get; set; } // Navigation property: Represents the clinic associated with this department
    }

}
