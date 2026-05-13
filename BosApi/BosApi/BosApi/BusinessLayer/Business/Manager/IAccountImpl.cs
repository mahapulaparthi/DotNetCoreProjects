using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BosApi.BusinessLayer.Business.Entities.Accounts;

namespace BosApi.BusinessLayer.Business.Manager
{
    public interface IAccountImpl
    {
        bool OpenAccount(Account account);
    }
}
