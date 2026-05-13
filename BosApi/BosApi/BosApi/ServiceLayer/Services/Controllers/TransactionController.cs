using BosApi.BusinessLayer.Business.Entities.Transactions;
using BosApi.BusinessLayer.Business.Manager;
using BosApi.BusinessLayer.Business.Mappers;
using BosApi.ServiceLayer.Services.Dtos;
using BosApi.ServiceLayer.Services.Validatiors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NLog;

namespace BosApi.ServiceLayer.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger(); // NLog logger
        private AccountValidator Validator { get; set; }
        private DtoMapper MapAccount { get; set; }
        private AccountManager AccountManager { get; set; }
        public TransactionController()
        {
            Validator = new AccountValidator();
            MapAccount = new DtoMapper();
            AccountManager = new AccountManager();
        }
        [HttpPut]
        [Route("/Deposit")]
        public IActionResult Deposit(int accountNo, double amount)
        {
            if(!ModelState.IsValid)
            {
                logger.Warn($"Invalid data received for deposit into Account Number: {accountNo}");
                return BadRequest("Invalid data");
            }
            try
            {
                logger.Info($"Deposit Request Received for Account Number: {accountNo}, Amount: {amount}");
                Validator.Deposit(accountNo, amount);
                logger.Info($"Deposit Request Validated for Account Number: {accountNo}");

                bool result = AccountManager.Deposit(accountNo, amount);
                logger.Info($"Deposit Processed for Account Number: {accountNo}, Amount: {amount}");
                logger.Info($"Deposit Stored for Account Number: {accountNo}");

                if (!result)
                {
                    return BadRequest("Amount not deposited");
                }

                logger.Info($"Deposit Response Returned for Account Number: {accountNo}");
                return Ok("Amount Successfully Deposited.");

            }
            catch (Exception ex)
            {
                logger.Error(ex, $"An error occurred during deposit for Account Number: {accountNo}");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("/Withdraw")]
        public IActionResult Withdraw(int accountNo, double amount, string pin)
        {
            if (!ModelState.IsValid)
            {
                logger.Warn($"Invalid data received for withdrawal from Account Number: {accountNo}");
                return BadRequest("Invalid data");
            }
            try
            {
                logger.Info($"Withdrawal Request Received for Account Number: {accountNo}, Amount: {amount}");
                Validator.Withdraw(accountNo, amount, pin);
                logger.Info($"Withdrawal Request Validated for Account Number: {accountNo}");

                bool result = AccountManager.Withdraw(accountNo, amount, pin);
                logger.Info($"Withdrawal Processed for Account Number: {accountNo}, Amount: {amount}");
                logger.Info($"Withdrawal Stored for Account Number: {accountNo}");
                
                if (!result)
                {
                    return BadRequest("Amount not withdrawn");
                }
                
                logger.Info($"Withdrawal Response Returned for Account Number: {accountNo}");
                return Ok("Amount Successfully withdrawn.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"An error occurred during withdrawal for Account Number: {accountNo}");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("/transfer")]
        public IActionResult TransferMoney(TransferDto transferInput)
        {
            if (!ModelState.IsValid)
            {
                logger.Warn("Invalid data received for money transfer.");
                return BadRequest();
            }

            try
            {
                logger.Info("Money Transfer Request Received");
                string pin = transferInput.PinNumber;
                Validator.Transfer(transferInput, pin);

                logger.Info("Money Transfer Request Validated");

                Transfer transfer = MapAccount.MapToTransfer(transferInput);
                bool isTransferred = AccountManager.Transfer(transfer, pin);
                logger.Info("Money Transfer Processed");
                logger.Info("Money Transfer Stored");

                if (!isTransferred)
                {
                    return BadRequest("Amount not transferred");
                }

                logger.Info("Money Transfer Response Returned");
                return Ok("Amount Successfully transferred.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "An error occurred during money transfer.");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("/checkBalance")]
        public IActionResult CheckBalance(int accountNo, string pinNo)
        {
            try
            {
                logger.Info($"Balance Check Request Received for Account Number: {accountNo}");
               
                Validator.CheckBalance(accountNo, pinNo);
                logger.Info($"Balance Check Request Validated for Account Number: {accountNo}");
                
                double balanceAmount=AccountManager.CheckBalance(accountNo, pinNo);
                logger.Info($"Balance Check Processed for Account Number: {accountNo}, Balance: {balanceAmount}");

                logger.Info($"Balance Check Response Returned for Account Number: {accountNo}");
                return Ok($"your account balance is {balanceAmount}");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"An error occurred during balance check for Account Number: {accountNo}");
                return BadRequest(ex.Message);
            }
        }
    }
}
