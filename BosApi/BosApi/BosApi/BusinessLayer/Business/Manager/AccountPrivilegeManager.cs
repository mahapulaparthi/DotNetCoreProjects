using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Exceptions;

namespace BosApi.BusinessLayer.Business.Manager
{
    public class AccountPrivilegeManager
    {

        // Static dictionary to hold privileges and their corresponding values
        private static Dictionary<Privilege, double> privileges;

        // Static constructor to initialize the privileges dictionary
        static AccountPrivilegeManager()
        {
            privileges = new Dictionary<Privilege, double>
        {
            { Privilege.PREMIUM, 100000.00 },
            { Privilege.GOLD, 50000.00 },
            { Privilege.SILVER, 25000.00 }
        };
        }

        public static double GetPrivilegeLimit(Privilege privilege)
        {
            double limit = 0.0;
            // Check if the privilege exists in the dictionary
            if (privileges.ContainsKey(privilege))
            {
                limit = privileges[privilege];
            }
            else
                throw new InValidPrivilegeException("Invalid Privilege"); // Throw an exception if not found
            return limit;
        }
    }
}
