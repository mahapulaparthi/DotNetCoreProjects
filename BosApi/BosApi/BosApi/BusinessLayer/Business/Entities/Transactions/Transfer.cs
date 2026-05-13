using BosApi.BusinessLayer.Business.Entities.Accounts;

namespace BosApi.BusinessLayer.Business.Entities.Transactions
{
    public class Transfer
    {
        public int FromAccount { get; set; }
        public int ToAccount { get; set; }
        public double Amount { get; set; }
        public TransferMode TransferMode { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
