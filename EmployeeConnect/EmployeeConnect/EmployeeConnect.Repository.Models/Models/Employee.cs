using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeConnect.Repository.Models.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        [Required]
        public string EmployeeId { get; set; }
        [Required]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public OfficialInfo OfficialInfo { get; set; }
        public PersonalInfo PersonalInfo { get; set; }
        public KycInfo KycInfo { get; set; }   
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
