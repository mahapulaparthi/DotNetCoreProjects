using CMD.Clinics.API.DTOs.Clinics;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMD.Clinics.API.DTOs.Clinics
{
    public class ClinicScheduleDto
    {
        [Required(ErrorMessage = "Opening hours are required.")] // Ensures that OpeningHours is provided and not empty
        public string OpeningHours { get; set; }

        [Required(ErrorMessage = "Closing hours are required.")] // Ensures that ClosingHours is provided and not empty
        public string ClosingHours { get; set; }

        //[Required(ErrorMessage = "Day of the week is required.")] // Ensures that the Day (of the week) is provided and not empty
        //public DayOfWeek Day { get; set; } // Represents the day of the week (e.g., Monday, Tuesday)
    }

}