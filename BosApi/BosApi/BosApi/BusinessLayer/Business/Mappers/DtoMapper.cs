using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Entities.Transactions;
using BosApi.BusinessLayer.Business.Exceptions;
using BosApi.ServiceLayer.Services.Dtos;

namespace BosApi.BusinessLayer.Business.Mappers
{
    public class DtoMapper
    {
        public Savings MapToSavings(SavingsDto savingsDto)
        {
            Savings savingsAccount = new Savings();
            savingsAccount.Name = savingsDto.Name;
            savingsAccount.Gender = savingsDto.Gender;
            savingsAccount.PinNumber = savingsDto.PinNumber;
            savingsAccount.DateOfBirth = DateTime.Parse(savingsDto.DateOfBirth);

            if (savingsDto.Privilege == 1)
            {
                savingsAccount.Privilege = Privilege.PREMIUM;
            }
            else if (savingsDto.Privilege == 2)
            {
                savingsAccount.Privilege = Privilege.GOLD;
            }
            else if (savingsDto.Privilege == 3)
            {
                savingsAccount.Privilege = Privilege.SILVER;
            }
            else
            {
                throw new InValidPrivilegeException("You have selected Invalid Privilege");
            }
            return savingsAccount;
        }
        public Current MapToCurrent(AccountDto accountDto)
        {
            CurrentDto currentDto = (CurrentDto)accountDto;
            Current current = new Current();
            current.Name = currentDto.Name;
            current.CompanyName = currentDto.CompanyName;
            current.RegistrationNo = currentDto.RegistrationNumber;
            current.PinNumber = currentDto.PinNumber;
            if (currentDto.Privilege == 1)
            {
                current.Privilege = Privilege.PREMIUM;
            }
            else if (currentDto.Privilege == 2)
            {
                current.Privilege = Privilege.GOLD;
            }
            else if (currentDto.Privilege == 3)
            {
                current.Privilege = Privilege.SILVER;
            }
            else
            {
                throw new InValidPrivilegeException("You have selected Invalid Privilege");
            }

            return current;
        }
        public Transfer MapToTransfer(TransferDto account)
        {
            Transfer transferDetails = new Transfer();
            transferDetails.FromAccount =account.FromAccount;
            transferDetails.ToAccount = account.ToAccount;
            transferDetails.Amount = account.Amount;

            if (account.TransferMode == 1)
            {
                transferDetails.TransferMode = TransferMode.IMPS;
            }
            else if (account.TransferMode == 2)
            {
                transferDetails.TransferMode = TransferMode.RTGS;
            }
            else if (account.TransferMode == 3)
            {
                transferDetails.TransferMode = TransferMode.NEFT;
            }
            else
            {
                throw new InvalidModeCastingException("You have selected Invalid TransferMode");
            }
            return transferDetails;
        }
    }
}
