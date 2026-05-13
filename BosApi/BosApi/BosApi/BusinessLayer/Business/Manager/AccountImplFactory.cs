using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.BusinessLayer.Business.Manager
{
    public class AccountImplFactory
    {
        //Dictionary AccountImpls
        private static Dictionary<string, IAccountImpl> AccountImpls = new Dictionary<string, IAccountImpl>();
        static AccountImplFactory()
        {
            AccountImpls.Add("Savings", new SavingsAccountImpl());
            AccountImpls.Add("Current", new CurrentAccountImpl());
        }
        public static IAccountImpl Create(string accountType)
        {
            //Add exception 
            return AccountImpls[accountType];
        }
    }
}
