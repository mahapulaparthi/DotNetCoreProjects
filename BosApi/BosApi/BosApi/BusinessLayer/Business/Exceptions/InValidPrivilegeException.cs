using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Exceptions
{
    public class InValidPrivilegeException : Exception
    {
        // Constructor that takes a message to describe the error when an invalid privilege is encountered
        public InValidPrivilegeException(string message) : base(message) { }
    }

}
