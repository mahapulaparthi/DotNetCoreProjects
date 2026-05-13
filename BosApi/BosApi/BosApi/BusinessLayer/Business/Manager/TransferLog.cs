using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Entities.Transactions;

namespace BosApi.BusinessLayer.Business.Manager
{
    public class TransferLog
    {
        // Dictionary to store transfer logs by date
        /*public Dictionary<DateTime, List<Transfer>> transferLog = new Dictionary<DateTime, List<Transfer>>();

        // Property to get all transfers
        public List<Transfer> GetTransfers(Account account)
        {
            // List to hold transfers for the given account
            List<Transfer> transfers = new List<Transfer>();

            // Get today's date
            DateTime today = DateTime.Today;

            // Check if today's date exists in the transfer log
            if (transferLog.ContainsKey(today))
            {
                // Get the transfers for today
                List<Transfer> todaysTransfers = transferLog[today];

                // Iterate through each transfer and check which of the transfers is for the given account
                foreach (Transfer transfer in todaysTransfers)
                {
                    // Check if the account is the sender of the transfer
                    if (account.Name.Equals(transfer.FromAccount.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        transfers.Add(transfer);
                    }
                }
            }

            // Return the transfers for the specified account
            return transfers;
        }

        // Method to log a transfer
        public void LogTransfer(Transfer transfer)
        {
            DateTime today = DateTime.Today; // Get today's date

            // Check if there is already an entry for today
            if (transferLog.ContainsKey(today))
            {
                // If it exists, add the transfer to the existing list
                transferLog[today].Add(transfer);
                /*
				List<Transfer> transfers = new List<Transfer>();
				transfers = transferLog[today];
				transfers.Add(transfer);
				
            }
        }*/
    }
}
