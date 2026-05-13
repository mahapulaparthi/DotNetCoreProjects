using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeConnect.Repository.Models.Models
{
    public class PersonalInfo
    {
        [Key]
        public int Id { get; set; }
        public string PersonalMail { get; set; }
        public string Gender { get; set; }
        public string BloodGroup { get; set; }
        public string DOB { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public int EmpId { get; set; }
        public Employee Employee { get; set; }
    }
}
