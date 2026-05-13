namespace BosApi.BusinessLayer.Business.Entities.Accounts
{
    public class Current : Account
    {
        // The name of the company associated with the account or business.
        public string CompanyName { get; set; }

        // The URL of the company's official website.
        public string WebsiteUrl { get; set; }

        // The registration number of the company, typically used for legal or business identification.
        public string RegistrationNo { get; set; }

    }
}
