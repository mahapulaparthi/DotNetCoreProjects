using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Manager;
using BosApi.BusinessLayer.Business.Mappers;
using BosApi.ServiceLayer.Services.Dtos;
using BosApi.ServiceLayer.Services.Validatiors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using NLog;
using System.Net.NetworkInformation;
using System.Numerics;

namespace BosApi.ServiceLayer.Services.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger(); // Add NLog logger
        private AccountValidator Validator { get; set; }
        private DtoMapper MapAccount { get; set; }
        private AccountManager AccountManager { get; set; }
        public AccountController()
        {
            Validator = new AccountValidator();
            MapAccount = new DtoMapper();
            AccountManager = new AccountManager();
        }

        [HttpPost]
        [Route("/savings")]
        public IActionResult CreateSavingsAccount(SavingsDto accountDto)
        {
            if (!ModelState.IsValid)
            {
                logger.Warn("Invalid data received for opening a Savings Account.");
                return BadRequest();
            }
            try
            {
                logger.Info("Savings Account Opening Request Received");
                Validator.CreateIAccountValidator("Savings");
                logger.Info("Savings Account Opening Request Validated");

                Validator.Open(accountDto);

                Savings mappedAccount=MapAccount.MapToSavings(accountDto);
                logger.Info("Savings Account Data Processed");

                AccountManager.CreateIAccountImpl("Savings");
                bool result=AccountManager.Open(mappedAccount);
                logger.Info("Savings Account Data Stored");

                if (!result)
                {
                    logger.Warn("Invalid data received for opening a Savings Account.");
                    return BadRequest();
                }
                
                logger.Info("Savings Account Opening Response Returned");
                return Ok("Savings Account Successfully Created.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "An error occurred while opening a Savings Account.");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("/current")]
        public IActionResult CreateCurrentAccount(CurrentDto accountDto)
        {
            if (!ModelState.IsValid)
            {
                logger.Warn("Invalid data received for opening a Current Account.");
                return BadRequest();
            }
            try
            {
                logger.Info("Current Account Opening Request Received");
                Validator.CreateIAccountValidator("Current");
                logger.Info("Current Account Opening Request Validated");

                Validator.Open(accountDto);
                Current mappedAccount = MapAccount.MapToCurrent(accountDto);
                logger.Info("Current Account Data Processed");

                AccountManager.CreateIAccountImpl("Current");
                bool result = AccountManager.Open(mappedAccount);
                logger.Info("Current Account Data Stored");
                
                if (!result)
                {
                    return BadRequest("Account not Created");
                }
                
                logger.Info("Current Account Opening Response Returned");
                return Ok("Current Account Successfully Created.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "An error occurred while opening a Current Account.");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("/Close")]
        public IActionResult CloseAccount(int accountNo,string pin)
        {
            if (!ModelState.IsValid)
            {
                logger.Warn("Invalid data received for closing an account.");
                return BadRequest("Invalid data");
            }

            try
            {
                logger.Info($"Account Closure Request Received for Account Number: {accountNo}");
                Validator.Close(accountNo,pin);
                logger.Info($"Account Closure Request Validated for Account Number: {accountNo}");
                
                bool isClosed = AccountManager.Close(accountNo, pin);
                logger.Info($"Account Closure Processed for Account Number: {accountNo}");
                logger.Info($"Account Closure Stored for Account Number: {accountNo}");
                
                if (!isClosed)
                {
                    return BadRequest("Account not closed");
                }
                
                logger.Info($"Account Closure Response Returned for Account Number: {accountNo}");
                return Ok("your Account is Successfully Closed");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"An error occurred while closing the account with Account Number: {accountNo}");
                return BadRequest(ex.Message);
            }
        }
    }
}
