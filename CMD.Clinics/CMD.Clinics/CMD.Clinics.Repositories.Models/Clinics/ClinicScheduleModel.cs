using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.Repositories.Models.Clinics
{
    public class ClinicScheduleModel
    {
        [Key] // Marks ClinicScheduleId as the primary key for the ClinicScheduleModel
        public long ClinicScheduleId { get; set; }

        public string OpeningHours { get; set; } // Represents the opening hours for the clinic on a specific day

        public string ClosingHours { get; set; } // Represents the closing hours for the clinic on a specific day

        //public DayOfWeek Day { get; set; } // Represents the day of the week for the clinic schedule (e.g., Monday, Tuesday)

        public long ClinicId { get; set; } // Foreign key: Represents the ID of the associated clinic

        public ClinicModel Clinic { get; set; } // Navigation property: Represents the clinic associated with this schedule
    }

}
