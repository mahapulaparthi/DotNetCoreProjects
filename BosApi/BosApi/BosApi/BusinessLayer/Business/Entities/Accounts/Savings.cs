namespace BosApi.BusinessLayer.Business.Entities.Accounts
{
    public class Savings : Account
    {
        // The date of birth of the individual or account holder.
        public DateTime DateOfBirth { get; set; }

        // The gender of the individual, typically represented as "Male", "Female", or other.
        public string Gender { get; set; }

        // The phone number associated with the individual or account holder, used for contact purposes.
        public string PhoneNo { get; set; }

    }
}
