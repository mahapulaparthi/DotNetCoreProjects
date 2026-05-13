using System.ComponentModel.DataAnnotations;

namespace BosApi.DataLayer.Model
{
    public class AccountModel
    {
        [Key]
        public int Id { get; set; }
        // Account number of the account holder, typically unique for each account.
        [Required]
        public int AccountNo { get; set; }

        // Name of the account holder.
        public string Name { get; set; }

        // Pin number used for authentication and security when accessing the account.
        [Required]
        public string PinNumber { get; set; }

        // Current balance in the account. This represents the available funds.
        [Required]
        public double Balance { get; set; }

        // Indicates whether the account is active or closed. True if active, false if closed.
        [Required]
        public bool IsActive { get; set; }

        // The date the account was activated. This is the date the account was first opened.
        public DateTime ActivatedDate { get; set; }

        // The date the account was closed. This will be set when the account is closed, and could be default if the account is still active.
        public DateTime ClosedDate { get; set; }
        public Privilege Privilege { get; set; }
    }
}
