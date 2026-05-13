using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BosApi.DataLayer.Repositories
{
    public class AccountRepositoryFactory
    {
        private static Dictionary<string, IAccountRepositoryImpl> AccountRepositoryImpls = new Dictionary<string, IAccountRepositoryImpl>();

        static AccountRepositoryFactory()
        {
            AccountRepositoryImpls.Add("List", new AccountRepositoryCollection());
            AccountRepositoryImpls.Add("LocalDatabase", new AccountRepositoryADONet());
            AccountRepositoryImpls.Add("ServerDatabase", new EFAccountRepository());
        }
        public static IAccountRepositoryImpl Create()
        {
            string repoType = "ServerDatabase";
            return AccountRepositoryImpls[repoType];
        }
    }
}
