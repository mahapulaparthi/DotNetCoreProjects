using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Exceptions;

namespace BosApi.BusinessLayer.Business.Manager
{
    public class CurrentAccountImpl : IAccountImpl
    {
        Account Account = new Account();
        public bool OpenAccount(Account account)
        {
            Current currentAccount = (Current)account;
            bool isOpened = false;
            bool IsValid = false;
            try
            {
                IsValid = CheckRegistrationValidity(currentAccount.RegistrationNo);
                isOpened = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                isOpened = false;
            }
            return isOpened;
        }
        public bool CheckRegistrationValidity(string registrationNo)
        {
            bool isValid = true;
            if (string.IsNullOrEmpty(registrationNo))
            {
                throw new InvalidRegistrationNoException("Not a Valid Registration Number");
            }
            return isValid;
        }
    }
}
