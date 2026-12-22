using System.ComponentModel.DataAnnotations;

namespace WBP.Models
{
    public class Client
    {
        [Key]
        public int ClientID { get; set; }

        public string C_FirstName { get; set; } = null!;
        public string C_LastName { get; set; } = null!;
        public string ClntPassword { get; set; } = null!;
        public string ClntEmail { get; set; } = null!;

        public string? CompanyName { get; set; }
        public bool Verified { get; set; } = false;

        // One to Many 
        public List<Job> Jobs { get; set; } = new List<Job>();

        // One to Many 
        public List<Review> Reviews { get; set; } = new List<Review>();

        // One to Many Multi valued
        public List<Client_Address> Client_Addresses { get; set; } = new List<Client_Address>();

        // One to Many 
        public List<Message> SentMessages { get; set; } = new List<Message>();
        public List<Message> ReceivedMessages { get; set; } = new List<Message>();
        public List<Notification> Notifications { get; set; } = new List<Notification>();
    }
}

