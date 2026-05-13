namespace BosApi.ServiceLayer.Services.Dtos
{
    public class TransferDto
    {
        public int FromAccount { get; set; }
        public int ToAccount { get; set; }
        public double Amount { get; set; }
        public int TransferMode { get; set; }
        public string PinNumber { get; set; }
    }
}
