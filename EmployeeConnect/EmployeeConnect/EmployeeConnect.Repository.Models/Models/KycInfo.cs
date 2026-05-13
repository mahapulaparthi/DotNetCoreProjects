using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeConnect.Repository.Models.Models
{
    public class KycInfo
    {
        [Key]
        public int KycId { get; set; }
        public string PanCardNumber { get; set; }
        public string AadharNumber { get;set; }
        public string UANNumber { get; set; }
        public string PFNumber { get; set; }
        public string BankName { get; set; }
        public string BankAccountNo { get; set; }
        public string IFSCCode { get; set; }
        public string NameOnBankRecord { get; set; }
        public int EmpId { get; set; }
        public Employee Employee { get; set; }
    }
}
