using BosApi.BusinessLayer.Business.Entities.Accounts;
using BosApi.BusinessLayer.Business.Entities.Transactions;

namespace BosApi.DataLayer.Model
{
    public class TransferModel
    {
        public int Id { get; set; }
        public int FromAccount { get; set; }
        public int ToAccount { get; set; }
        public double Amount { get; set; }
        public TransferMode TransferMode { get; set; }
        public DateTime TransferDate { get; set; }
    }
}
