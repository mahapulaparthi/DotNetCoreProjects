using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeConnect.Repository.Models.Models
{
    public class OfficialInfo
    {
        [Key]
        public int Id { get; set; }
        public string OfficialMail { get; set; }
        public string DateofJoining { get; set; }
        public string WorkLocation { get; set; }
        public string ProjectName { get; set; }
        public string ReportManager { get; set; }
        public string Designation { get; set; }
        public int EmpId { get; set; }
        public Employee Employee { get; set; }
    }
}
