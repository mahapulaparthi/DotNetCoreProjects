using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Exceptions;

namespace BosApi.BusinessLayer.Business.Manager
{
    public class SavingsAccountImpl : IAccountImpl
    {
        public bool OpenAccount(Account account)
        {
            Savings savingsAccount = (Savings)account;
            bool isOpened = false;
            bool isValid = false;
            try
            {
                isValid = CheckAgeValidity(savingsAccount.DateOfBirth);
                isOpened = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                isOpened = false;
            }
            return isOpened;
        }
        protected bool CheckAgeValidity(DateTime DateOfBirth)
        {
            bool isValid = true;
            if (DateTime.Now.Year - DateOfBirth.Year < 18)
            {
                throw new InvalidAgeException("Age Should be greater than 18");
            }
            return isValid;
        }
    }
}
